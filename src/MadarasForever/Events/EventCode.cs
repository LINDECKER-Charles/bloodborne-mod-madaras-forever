using System.Buffers.Binary;
using Bloodborne.Formats;

namespace MadarasForever.Events;

/// <summary>Comparison types of the condition instructions, as the game numbers them (common event 6789 tests <c>&gt;=</c> with 4).</summary>
internal enum Comparison : byte
{
    Equal = 0,
    NotEqual = 1,
    Greater = 2,
    Less = 3,
    GreaterOrEqual = 4,
    LessOrEqual = 5,
}

/// <summary>
/// The event instructions the mod writes or checks, numbered as in the game's <c>event/common.emedf.dcx</c>. Each layout
/// is copied from an instruction of the game, cited on its method (<c>EventCodeTests</c> holds the game's bytes):
/// arguments are aligned to their size and the whole is padded to 4 bytes.
/// </summary>
internal static class EventCode
{
    /// <summary>The player's entity.</summary>
    public const int Player = 10000;

    /// <summary>Item type of goods for the item instructions.</summary>
    public const byte Goods = 3;

    /// <summary>The condition group an event waits on.</summary>
    public const sbyte Main = 0;

    /// <summary>Instructions that end an event: nothing may follow one in a line appended to event 0.</summary>
    public static readonly IReadOnlySet<(int Bank, int Id)> Ends = new HashSet<(int, int)>
    {
        (1000, 2), (1000, 4), (1000, 6), (1000, 8), (1003, 2), (1003, 4), (1003, 6), (1003, 8), (1003, 10), (1003, 13),
        (1003, 16), (1005, 2),
    };

    /// <summary>
    /// 2000:0 — starts <paramref name="eventId"/> in <paramref name="slot"/> with <paramref name="arguments"/>, which its
    /// parameters copy into its instructions. An event without parameters gets one 0 (m27 event 0 starts 12700909 so).
    /// </summary>
    public static EmevdInstruction Start(int slot, long eventId, params int[] arguments) =>
        new(2000, 0, Args.Of(w =>
        {
            w.Int(slot).Int(checked((int)eventId));
            foreach (var argument in arguments)
            {
                w.Int(argument);
            }
        }));

    /// <summary>0:0 — registers in <paramref name="group"/>: <paramref name="target"/> is in <paramref name="state"/> (m27 event 12704401).</summary>
    public static EmevdInstruction IfGroup(sbyte group, bool state, sbyte target) =>
        new(0, 0, Args.Of(w => w.Byte(group).Byte(state ? 1 : 0).Byte(target)));

    /// <summary>
    /// 3:0 — registers in <paramref name="group"/>: <paramref name="flag"/> is in <paramref name="state"/> (m27 event
    /// 12704401). A negative group is an OR group.
    /// </summary>
    public static EmevdInstruction IfFlag(sbyte group, bool state, int flag) =>
        new(3, 0, Args.Of(w => w.Byte(group).Byte(state ? 1 : 0).Byte(0).Int(flag)));

    /// <summary>3:4 — registers in <paramref name="group"/>: the player owns goods <paramref name="item"/> (m27 event 12704401).</summary>
    public static EmevdInstruction IfOwnsGoods(sbyte group, int item) =>
        new(3, 4, Args.Of(w => w.Byte(group).Byte(Goods).Int(item).Byte(1)));

    /// <summary>3:6 — registers in <paramref name="group"/>: the game's multiplayer state is <paramref name="state"/> (m27 event 12704401).</summary>
    public static EmevdInstruction IfMultiplayerState(sbyte group, byte state) =>
        new(3, 6, Args.Of(w => w.Byte(group).Byte(state)));

    /// <summary>3:29 — registers in <paramref name="group"/>: the number of clients of a type compares to <paramref name="count"/> (m27 event 12704401).</summary>
    public static EmevdInstruction IfClientCount(sbyte group, byte clientType, Comparison comparison, byte count) =>
        new(3, 29, Args.Of(w => w.Byte(group).Byte(clientType).Byte((int)comparison).Byte(count)));

    /// <summary>4:5 — registers in <paramref name="group"/>: the player has special effect <paramref name="spEffect"/> (m27 event 12704401).</summary>
    public static EmevdInstruction IfPlayerHasEffect(sbyte group, int spEffect) =>
        new(4, 5, Args.Of(w => w.Byte(group).Int(Player).Int(spEffect).Byte(1)));

    /// <summary>4:0 — registers in <paramref name="group"/>: the character <paramref name="entity"/> is dead (m27 event 12700909).</summary>
    public static EmevdInstruction IfCharacterDead(sbyte group, int entity) =>
        new(4, 0, Args.Of(w => w.Byte(group).Int(entity).Byte(1)));

    /// <summary>1000:4 — ends the event and starts it over (m27 event 12704401).</summary>
    public static EmevdInstruction Restart() => new(1000, 4, Args.Of(w => w.Byte(1)));

    /// <summary>1001:1 — waits <paramref name="frames"/> frames (common event 9350).</summary>
    public static EmevdInstruction WaitFrames(int frames) => new(1001, 1, Args.Of(w => w.Int(frames)));

    /// <summary>1003:101 — jumps to label <paramref name="label"/> when <paramref name="flag"/> is in <paramref name="state"/> (m27 event 12704401).</summary>
    public static EmevdInstruction GotoIfFlag(byte label, bool state, int flag) =>
        new(1003, 101, Args.Of(w => w.Byte(label).Byte(state ? 1 : 0).Byte(0).Int(flag)));

    /// <summary>
    /// 1003:101 on the event's own flag — jumps to label <paramref name="label"/> when the event already ran to its end, its
    /// flag being on from then on (m27 event 12700909).
    /// </summary>
    public static EmevdInstruction GotoIfDone(byte label) =>
        new(1003, 101, Args.Of(w => w.Byte(label).Byte(1).Byte(1).Int(0)));

    /// <summary>1014:<paramref name="label"/> — a label, the target of a jump (m27 event 12704401).</summary>
    public static EmevdInstruction Label(int label) => new(1014, label);

    /// <summary>2003:2 — sets one flag (m27 event 12704401).</summary>
    public static EmevdInstruction SetFlag(int flag, bool state) => new(2003, 2, Args.Of(w => w.Int(flag).Byte(state ? 1 : 0)));

    /// <summary>2003:4 — awards an item lot, as a pickup does (m27 event 12700909).</summary>
    public static EmevdInstruction AwardLot(int lot) => new(2003, 4, Args.Of(w => w.Int(lot)));

    /// <summary>2006:2 — shows the effect a map places at <paramref name="entity"/> (m27 event 12704401).</summary>
    public static EmevdInstruction ShowMapSfx(int entity) => new(2006, 2, Args.Of(w => w.Int(entity)));

    /// <summary>2006:1 — removes the effect a map places at <paramref name="entity"/>, its root only as the game does (m27 event 12704401).</summary>
    public static EmevdInstruction HideMapSfx(int entity) => new(2006, 1, Args.Of(w => w.Int(entity).Byte(1)));

    /// <summary>Little-endian argument bytes, each aligned to its own size, the whole padded to 4 bytes.</summary>
    private sealed class Args
    {
        private readonly List<byte> _bytes = [];

        public static byte[] Of(Action<Args> write)
        {
            var args = new Args();
            write(args);
            args.Align(4);
            return [.. args._bytes];
        }

        public Args Byte(int value)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(value, sbyte.MinValue);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, byte.MaxValue);
            _bytes.Add(unchecked((byte)value));
            return this;
        }

        public Args Int(int value)
        {
            Align(4);
            Span<byte> buffer = stackalloc byte[4];
            BinaryPrimitives.WriteInt32LittleEndian(buffer, value);
            _bytes.AddRange(buffer);
            return this;
        }

        private void Align(int size)
        {
            while (_bytes.Count % size != 0)
            {
                _bytes.Add(0);
            }
        }
    }
}
