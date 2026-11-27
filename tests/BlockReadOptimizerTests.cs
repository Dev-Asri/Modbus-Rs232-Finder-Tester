using ModbusStudio.Core.Models;
using ModbusStudio.Core.Optimization;

namespace ModbusStudio.Tests;

public sealed class BlockReadOptimizerTests
{
    [Fact]
    public void BuildReadBlocks_GroupsAdjacentAndSmallGaps_SeparatesByFunctionCode()
    {
        var regs = new List<RegisterDefinition>
        {
            new() { Id = "r1", FunctionCode = 3, Address = 0, Length = 2 },
            new() { Id = "r2", FunctionCode = 3, Address = 5, Length = 1 },   // gap = 3 <= 10 -> merge (0..6)
            new() { Id = "r3", FunctionCode = 3, Address = 30, Length = 1 },  // gap = 24 > 10 -> new block
            new() { Id = "r4", FunctionCode = 4, Address = 10, Length = 1 },  // FC04 -> separate block
            new() { Id = "w1", FunctionCode = 3, Address = 50, Length = 1, Access = RegisterAccess.WriteOnly } // skipped
        };

        IReadOnlyList<ReadBlock> blocks = BlockReadOptimizer.BuildReadBlocks(regs, maxRegisterGap: 10);

        Assert.Equal(3, blocks.Count);

        Assert.Equal((byte)3, blocks[0].FunctionCode);
        Assert.Equal((ushort)0, blocks[0].StartAddress);
        Assert.Equal((ushort)6, blocks[0].Count);
        Assert.Equal(2, blocks[0].Registers.Count);

        Assert.Equal((byte)3, blocks[1].FunctionCode);
        Assert.Equal((ushort)30, blocks[1].StartAddress);
        Assert.Equal((ushort)1, blocks[1].Count);

        Assert.Equal((byte)4, blocks[2].FunctionCode);
        Assert.Equal((ushort)10, blocks[2].StartAddress);
        Assert.Equal((ushort)1, blocks[2].Count);
    }

    [Fact]
    public void BuildReadBlocks_Respects125RegisterProtocolLimit()
    {
        var regs = new List<RegisterDefinition>();
        for (ushort addr = 0; addr < 200; addr += 10)
            regs.Add(new RegisterDefinition { Id = $"r_{addr}", FunctionCode = 3, Address = addr, Length = 2 });

        IReadOnlyList<ReadBlock> blocks = BlockReadOptimizer.BuildReadBlocks(regs, maxRegisterGap: 15);

        Assert.True(blocks.Count >= 2);
        Assert.All(blocks, b => Assert.True(b.Count <= BlockReadOptimizer.MaxRegisterBlockSize));
    }

    [Fact]
    public void BuildReadBlocks_Respects2000CoilProtocolLimit()
    {
        var coils = new List<RegisterDefinition>
        {
            new() { Id = "c1", FunctionCode = 1, Address = 0, Length = 1 },
            new() { Id = "c2", FunctionCode = 1, Address = 1999, Length = 1 },
            new() { Id = "c3", FunctionCode = 1, Address = 2005, Length = 1 }
        };

        IReadOnlyList<ReadBlock> blocks = BlockReadOptimizer.BuildReadBlocks(coils, maxCoilGap: 2000);

        Assert.Equal(2, blocks.Count);
        Assert.Equal((ushort)2000, blocks[0].Count);
        Assert.Equal((ushort)1, blocks[1].Count);
    }
}
