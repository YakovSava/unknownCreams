using MedicalBrutalismMod;
using UnityEngine;

namespace UnknownCreams
{
    internal static class MedicalBrutalismCompat
    {
        internal static void Relieve(Limb limb, ConditionRelief relief, float doses)
        {
            ReduceBruise(limb, relief.Bruise * doses);
            ReduceLaceration(limb, relief.Laceration * doses);
            ReduceBurn(limb, relief.Burn * doses);
            ReduceMuscleStrain(limb, relief.MuscleStrain * doses);
        }

        private static void ReduceBruise(Limb limb, float amount)
        {
            if (amount <= 0f)
            {
                return;
            }

            if (!BruiseCondition.bruiseData.TryGetValue(limb, out BruiseCondition.BruiseData data) || !data.active)
            {
                return;
            }

            data.healAmount = Mathf.Max(0f, data.healAmount - amount);
            data.active = data.healAmount > 0f;
        }

        private static void ReduceLaceration(Limb limb, float amount)
        {
            if (amount <= 0f)
            {
                return;
            }

            if (!LacerationCondition.lacerationData.TryGetValue(limb, out LacerationCondition.LacerationData data) || !data.active)
            {
                return;
            }

            data.healAmount = Mathf.Max(0f, data.healAmount - amount);
            data.active = data.healAmount > 0f;
        }

        private static void ReduceBurn(Limb limb, float amount)
        {
            if (amount <= 0f || !BurningLimbCondition.IsBurnt(limb))
            {
                return;
            }

            BurningLimbCondition.BurntData data = BurningLimbCondition.burntByLimb[limb];
            data.healAmount = Mathf.Max(0f, data.healAmount - amount);
            if (data.healAmount <= 0f)
            {
                data.active = false;
                BurningLimbCondition.burntByLimb.Remove(limb);
            }
        }

        private static void ReduceMuscleStrain(Limb limb, float amount)
        {
            if (amount > 0f)
            {
                MuscleStrainCondition.AddStrain(limb, -amount);
            }
        }
    }
}
