// SPDX-License-Identifier: LicenseRef-PerryLink-AGPLNC-1.0
//
// More Chemical Expansions  Copyright (C) 2026 Alphard
// Licensed under AGPLNC-1.0 (PerryLink edition, revised 2026-12-21;
// LicenseRef-PerryLink-AGPLNC-1.0).
// See LICENSE and NOTICE for the full terms. No license is granted to
// Anthropic, PBC or any other Excluded Party. There is NO WARRANTY.
using System;

namespace MoreChemicalExpansions.core.data
{
    public sealed class RingBuffer<T>
    {
        private readonly T[] items;
        private int oldestIndex;

        public int Capacity => items.Length;
        public int Count { get; private set; }

        public RingBuffer(int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentOutOfRangeException(nameof(capacity));

            items = new T[capacity];
        }
        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= Count)
                    throw new ArgumentOutOfRangeException(nameof(index));

                return items[GetArrayIndex(index)];
            }
        }
        public void Add(T value)
        {
            if (Count == Capacity)
            {
                items[oldestIndex] = value;
                oldestIndex = (oldestIndex + 1) % Capacity;
                return;
            }

            items[GetArrayIndex(Count)] = value;
            Count++;
        }
        public bool TryRemoveOldest(out T value)
        {
            if (Count == 0)
            {
                value = default(T);
                return false;
            }

            value = items[oldestIndex];
            items[oldestIndex] = default(T);
            oldestIndex = (oldestIndex + 1) % Capacity;
            Count--;
            return true;
        }
        public void Clear()
        {
            Array.Clear(items, 0, Capacity);
            oldestIndex = 0;
            Count = 0;
        }
        private int GetArrayIndex(int index)
        {
            int remaining = Capacity - oldestIndex;
            return index < remaining ? oldestIndex + index : index - remaining;
        }
    }
}