using ModbusStudio.Core.Models;

namespace ModbusStudio.Core.Optimization;

/// <summary>
/// Represents a contiguous Modbus read request produced by <see cref="BlockReadOptimizer"/>.
/// </summary>
public sealed class ReadBlock
{
    public byte FunctionCode { get; init; }
    public ushort StartAddress { get; init; }
    public ushort Count { get; init; }
    public List<RegisterDefinition> Registers { get; } = new();
}

/// <summary>
/// Groups individual register/coil poll definitions into contiguous Modbus read blocks
/// without exceeding protocol limits (125 registers / 2000 coils).
/// </summary>
public static class BlockReadOptimizer
{
    public const ushort MaxRegisterBlockSize = 125;
    public const ushort MaxCoilBlockSize = 2000;

    public static IReadOnlyList<ReadBlock> BuildReadBlocks(
        IEnumerable<RegisterDefinition> definitions,
        ushort maxRegisterGap = 10,
        ushort maxCoilGap = 32)
    {
        var blocks = new List<ReadBlock>();

        var readableGroups = definitions
            .Where(d => d.Access != RegisterAccess.WriteOnly)
            .GroupBy(d => d.FunctionCode)
            .OrderBy(g => g.Key);

        foreach (var group in readableGroups)
        {
            byte fc = group.Key;
            bool isBitArea = fc is 1 or 2;
            ushort maxBlockSize = isBitArea ? MaxCoilBlockSize : MaxRegisterBlockSize;
            ushort maxGap = isBitArea ? maxCoilGap : maxRegisterGap;

            var sorted = group
                .OrderBy(d => d.Address)
                .ThenBy(d => d.Length)
                .ToList();

            ushort blockStart = 0;
            int blockEnd = 0;
            List<RegisterDefinition>? blockRegs = null;

            foreach (var reg in sorted)
            {
                ushort regLen = Math.Min(maxBlockSize, Math.Max((ushort)1, reg.Length));
                int regEnd = reg.Address + regLen;

                if (blockRegs is null)
                {
                    blockStart = reg.Address;
                    blockEnd = regEnd;
                    blockRegs = [reg];
                    continue;
                }

                int gap = reg.Address - blockEnd;
                int mergedEnd = Math.Max(blockEnd, regEnd);
                int mergedCount = mergedEnd - blockStart;

                if (gap <= maxGap && mergedCount <= maxBlockSize)
                {
                    blockEnd = mergedEnd;
                    blockRegs.Add(reg);
                }
                else
                {
                    blocks.Add(CreateBlock(fc, blockStart, blockEnd, blockRegs));
                    blockStart = reg.Address;
                    blockEnd = regEnd;
                    blockRegs = [reg];
                }
            }

            if (blockRegs is not null)
                blocks.Add(CreateBlock(fc, blockStart, blockEnd, blockRegs));
        }

        return blocks;
    }

    private static ReadBlock CreateBlock(byte fc, ushort start, int end, List<RegisterDefinition> regs)
    {
        var block = new ReadBlock
        {
            FunctionCode = fc,
            StartAddress = start,
            Count = (ushort)(end - start)
        };
        block.Registers.AddRange(regs);
        return block;
    }
}
