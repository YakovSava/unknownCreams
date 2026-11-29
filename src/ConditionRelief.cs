using System.Collections.Generic;

namespace UnknownCreams
{
    internal sealed class ConditionRelief
    {
        internal float Bruise;
        internal float Laceration;
        internal float Burn;
        internal float MuscleStrain;

        internal string Describe()
        {
            List<string> targets = new List<string>();
            AddTarget(targets, Bruise, "bruises");
            AddTarget(targets, Laceration, "lacerations");
            AddTarget(targets, Burn, "burns");
            AddTarget(targets, MuscleStrain, "muscle strain");

            if (targets.Count == 0)
            {
                return string.Empty;
            }

            return "With Medical Brutalism it also eases " + string.Join(", ", targets) + ".";
        }

        private static void AddTarget(List<string> targets, float amount, string name)
        {
            if (amount > 0f)
            {
                targets.Add(name);
            }
        }
    }
}
