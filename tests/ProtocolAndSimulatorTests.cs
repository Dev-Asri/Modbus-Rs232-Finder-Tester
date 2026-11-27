using ModbusStudio.Core.Models;
using ModbusStudio.Discovery;
using ModbusStudio.Simulator;
using ModbusStudio.Transport;

namespace ModbusStudio.Tests;

public sealed class ProtocolAndSimulatorTests
{
    [Fact]
    public void ModbusProtocolCodec_Crc16AndAsciiLrc_AreValid()
    {
        byte[] pdu = ModbusProtocolCodec.BuildReadRegistersPdu(ModbusFunctionCode.ReadHoldingRegisters, 0, 2);
        byte[] rtu = ModbusProtocolCodec.BuildRtuAdu(1, pdu);
        ModbusProtocolCodec.ValidateRtuCrc(rtu);

        byte[] ascii = ModbusProtocolCodec.BuildAsciiAduBytes(1, pdu);
        byte[] decoded = ModbusProtocolCodec.ParseAsciiAduToBinary(ascii);
        Assert.Equal((byte)1, decoded[0]);
        Assert.Equal(pdu, decoded[1..^1]);
    }

    [Theory]
    [InlineData((byte)0x01, "Geçersiz Fonksiyon")]
    [InlineData((byte)0x02, "Geçersiz Adres")]
    [InlineData((byte)0x03, "Geçersiz Değer")]
    [InlineData((byte)0x04, "Cihaz Hatası")]
    public void ModbusExceptionHelper_ReturnsTurkishDescriptions(byte code, string expectedSubstring)
    {
        string msg = ModbusExceptionHelper.GetTurkishDescription(code);
        Assert.Contains(expectedSubstring, msg);
    }

    [Fact]
    public async Task BuiltInSlave_SupportsAllFc01To16_Sniffer_Fc43_SunSpec_And_AutoScan()
    {
        await using var slave = new BuiltInModbusSlave();
        await slave.StartAsync(port: 0);

        var options = new ModbusConnectionOptions
        {
            TransportKind = ModbusTransportKind.Tcp,
            Host = "127.0.0.1",
            Port = slave.ActualPort,
            UnitId = 1,
            TimeoutMs = 2000,
            RetryCount = 1
        };

        await using var transport = new ModbusTcpTransport(options);
        var frames = new List<RawFrameRecord>();
        transport.RawFrameCaptured += (_, frame) => frames.Add(frame);

        await transport.ConnectAsync();
        Assert.True(transport.IsConnected);

        // FC 01 & FC 05 & FC 15 (Coils)
        await transport.WriteSingleCoilAsync(1, 0, true);
        await transport.WriteMultipleCoilsAsync(1, 1, [true, false, true]);
        bool[] coils = await transport.ReadCoilsAsync(1, 0, 4);
        Assert.Equal([true, true, false, true], coils);

        // FC 02 (Discrete Inputs)
        bool[] inputs = await transport.ReadDiscreteInputsAsync(1, 0, 4);
        Assert.Equal(4, inputs.Length);

        // FC 03 & FC 06 & FC 16 (Holding Registers)
        await transport.WriteSingleRegisterAsync(1, 30, 2250);
        await transport.WriteMultipleRegistersAsync(1, 31, [111, 222]);
        ushort[] regs = await transport.ReadHoldingRegistersAsync(1, 30, 3);
        Assert.Equal([2250, 111, 222], regs);

        // FC 04 (Input Registers)
        ushort[] inputRegs = await transport.ReadInputRegistersAsync(1, 10, 1);
        Assert.Single(inputRegs);

        // Exception 02 on unmapped address
        var ex = await Assert.ThrowsAsync<ModbusProtocolException>(() =>
            transport.ReadHoldingRegistersAsync(1, 9999, 1));
        Assert.Equal((byte)0x02, ex.ExceptionCode);

        // FC 43/14 Device Identification
        DeviceIdentity id = await transport.ReadDeviceIdentificationAsync(1, 0x02, 0x00);
        Assert.Equal("SampleCorp", id.VendorName);
        Assert.Equal("PM-100", id.ProductCode);

        // SunSpec Scanner
        var sunSpec = new SunSpecScanner();
        SunSpecScanResult sunResult = await sunSpec.ScanAsync(transport, 1);
        Assert.True(sunResult.Found);
        Assert.Equal((ushort)40000, sunResult.BaseAddress);
        Assert.Equal("SampleCorp", sunResult.Manufacturer);
        Assert.True(sunResult.Models.Count >= 2);

        // Address Scanner (mix of active and Exception 02)
        var addrScanner = new AddressScanner();
        IReadOnlyList<AddressScanEntry> scanEntries = await addrScanner.ScanRangeAsync(
            transport, 1, ModbusArea.HoldingRegister, 29, 32);
        Assert.Contains(scanEntries, e => e.Address == 30 && e.Status == AddressScanStatus.Active);
        Assert.Contains(scanEntries, e => e.Address == 29 && e.Status == AddressScanStatus.Exception02);

        // Sniffer captured TX and RX frames
        Assert.Contains(frames, f => f.Direction == FrameDirection.Tx);
        Assert.Contains(frames, f => f.Direction == FrameDirection.Rx);
    }

    [Fact]
    public async Task ConnectionAutoDiscoverer_FindsUnknownTcpPortAndUnitId_IncludingException02Response()
    {
        await using var slave = new BuiltInModbusSlave();
        await slave.StartAsync(port: 0);

        var discoverer = new ConnectionAutoDiscoverer();

        // 1. Discover on normal mapped address 0 across unknown port list & unit range
        var reqNormal = new TcpDiscoveryRequest
        {
            StartIp = "127.0.0.1",
            EndIp = "127.0.0.1",
            Ports = [slave.ActualPort],
            StartUnitId = 1,
            EndUnitId = 2,
            ProbeAddress = 0,
            TimeoutMs = 500,
            StopOnFirstMatch = true
        };

        IReadOnlyList<DiscoveredDeviceEntry> foundNormal = await discoverer.DiscoverTcpAsync(reqNormal);
        Assert.Single(foundNormal);
        Assert.Equal(slave.ActualPort, foundNormal[0].Options.Port);
        Assert.Equal((byte)1, foundNormal[0].UnitId);
        Assert.Contains("SampleCorp", foundNormal[0].DeviceIdentitySummary);

        // 2. Discover even when probeAddress is unmapped (Exception 02 proves device is alive)
        var reqUnmapped = new TcpDiscoveryRequest
        {
            StartIp = "127.0.0.1",
            EndIp = "127.0.0.1",
            Ports = [slave.ActualPort],
            StartUnitId = 1,
            EndUnitId = 1,
            ProbeAddress = 9999,
            TimeoutMs = 500
        };

        IReadOnlyList<DiscoveredDeviceEntry> foundException = await discoverer.DiscoverTcpAsync(reqUnmapped);
        Assert.Single(foundException);
        Assert.Contains("Exception 0x02", foundException[0].ResponseDetail);
    }

    [Fact]
    public async Task BuiltInSlave_SupportsIdempotentAsyncAndSyncDispose()
    {
        var slave = new BuiltInModbusSlave();
        await slave.StartAsync(port: 0);
        Assert.True(slave.IsRunning);

        await slave.DisposeAsync();
        Assert.False(slave.IsRunning);

        // Should not throw when DI container calls synchronous Dispose() on exit
        slave.Dispose();
        Assert.False(slave.IsRunning);
    }
}
