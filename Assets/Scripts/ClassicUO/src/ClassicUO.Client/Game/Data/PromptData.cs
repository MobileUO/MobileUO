// SPDX-License-Identifier: BSD-2-Clause

namespace ClassicUO.Game.Data
{
    internal enum ConsolePrompt
    {
        None,
        ASCII,
        Unicode
    }

    // MobileUO: primary constructors are not available in Unity's C#
    // internal readonly struct PromptData(ConsolePrompt prompt, ulong data)
    // {
    //     public readonly ConsolePrompt Prompt = prompt;
    //     public readonly ulong Data = data;
    // }

    internal readonly struct PromptData
    {
        public PromptData(ConsolePrompt prompt, ulong data)
        {
            Prompt = prompt;
            Data = data;
        }

        public readonly ConsolePrompt Prompt;
        public readonly ulong Data;
    }
}