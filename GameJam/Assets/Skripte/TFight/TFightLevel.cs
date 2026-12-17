using System;
using UnityEngine;

namespace TFight
{
    /// <summary>
    /// Podaci za jedan level: točni dijelovi koda (redom), lažni dijelovi i što se ispiše kad je složeno.
    /// Sve se uređuje u Inspectoru na TFightGame objektu.
    /// </summary>
    [Serializable]
    public class TFightLevel
    {
        [Tooltip("Zadatak koji igrač vidi iznad slotova.")]
        public string hint;

        [Tooltip("Dijelovi koda u TOČNOM redoslijedu. Broj dijelova = broj slotova.")]
        public string[] correctPieces;

        [Tooltip("Lažni dijelovi koji se razbacaju zajedno s točnima.")]
        public string[] decoyPieces;

        [Tooltip("Kod koji se ispiše u konzoli kad je level riješen (može imati više redova).")]
        [TextArea(2, 6)]
        public string completedCode;
    }
}
