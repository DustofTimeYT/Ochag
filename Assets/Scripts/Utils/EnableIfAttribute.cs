using System;
using UnityEngine;

namespace Game.Utils
{
    /// <summary>
    /// Делает поле в инспекторе активным только при совпадении значения указанного bool- или enum-поля.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field)]
    public class EnableIfAttribute : PropertyAttribute
    {
        /// <summary>
        /// Имя контролирующего поля в том же объекте или структуре.
        /// </summary>
        public string ConditionFieldName { get; }

        /// <summary>
        /// Допустимые целочисленные значения (1 для bool == true, либо значения enum).
        /// </summary>
        public int[] ExpectedValues { get; }

        /// <summary>
        /// Активирует поле, если bool-поле <paramref name="boolFieldName"/> равно <see langword="true"/>.
        /// </summary>
        public EnableIfAttribute(string boolFieldName)
        {
            ConditionFieldName = boolFieldName;
            ExpectedValues = new[] { 1 };
        }

        /// <summary>
        /// Активирует поле, если enum-поле <paramref name="enumFieldName"/> равно одному из <paramref name="expectedEnumValues"/>.
        /// </summary>
        public EnableIfAttribute(string enumFieldName, params int[] expectedEnumValues)
        {
            ConditionFieldName = enumFieldName;
            ExpectedValues = expectedEnumValues;
        }
    }
}
