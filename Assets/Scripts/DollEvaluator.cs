using System;
using UnityEngine;

public static class DollEvaluator
{
    public static DollEvaluationResult Evaluate(
        GameObject doll,
        Customer.EvaluationRequirement[] requirements,
        float requiredPercent)
    {
        if (doll == null)
            return DollEvaluationResult.Failure("The doll reference is missing.");

        if (float.IsNaN(requiredPercent) ||
            float.IsInfinity(requiredPercent) ||
            requiredPercent < 0f ||
            requiredPercent > 1f)
        {
            return DollEvaluationResult.Failure(
                "The required percentage must be between 0 and 1.");
        }

        if (requirements == null || requirements.Length == 0)
        {
            return DollEvaluationResult.Failure(
                "The customer has no evaluation requirements.");
        }

        DollAssembly assembly = doll.GetComponent<DollAssembly>();

        if (assembly == null)
            assembly = doll.GetComponentInChildren<DollAssembly>(true);

        if (assembly == null)
            return DollEvaluationResult.Failure(
                "DollAssembly was not found.");

        int matchedRequirements = 0;
        int totalRequirements = requirements.Length;

        foreach (Customer.EvaluationRequirement requirement in requirements)
        {
            if (requirement == null ||
                requirement.CheckablePart == Customer.Checkables.None)
                continue;

            if (!assembly.TryGetItemView(
                requirement.CheckablePart, out DollItemView view))
                continue;

            bool matched = false;

            switch (requirement.CheckType)
            {
                case Customer.RequirementType.ItemId:
                    matched =
                        !string.IsNullOrWhiteSpace(requirement.NeededPartID) &&
                        string.Equals(
                            view.ItemId,
                            requirement.NeededPartID,
                            StringComparison.Ordinal);
                    break;

                case Customer.RequirementType.MainColor:
                    matched = ColorsMatch(
                        view.MainColor,
                        requirement.NeededColor);
                    break;

                case Customer.RequirementType.AccentColor:
                    matched = ColorsMatch(
                        view.AccentColor,
                        requirement.NeededColor);
                    break;
            }

            if (matched)
                matchedRequirements++;
        }

        long payment = 0;

        PartPicker[] partPickers =
            doll.GetComponentsInChildren<PartPicker>();

        foreach (PartPicker partPicker in partPickers)
        {
            if (partPicker.price < 0)
                return DollEvaluationResult.Failure(
                    "A part has a negative price.");

            payment += (int)(partPicker.price * 0.5f);

            if (payment > int.MaxValue)
                return DollEvaluationResult.Failure(
                    "The calculated payment is too large.");
        }

        Pricer[] pricers = doll.GetComponentsInChildren<Pricer>();

        foreach (Pricer pricer in pricers)
        {
            if (pricer.price < 0)
                return DollEvaluationResult.Failure(
                    "A clothing item has a negative price.");

            payment += (int)(pricer.price * 0.5f);

            if (payment > int.MaxValue)
                return DollEvaluationResult.Failure(
                    "The calculated payment is too large.");
        }

        float matchPercent =
            (float)matchedRequirements / totalRequirements;

        bool isGood = matchPercent >= requiredPercent;

        return DollEvaluationResult.Success(
            isGood,
            (int)payment,
            matchedRequirements,
            totalRequirements,
            matchPercent);
    }

    private static bool ColorsMatch(Color first, Color second)
    {
        return Mathf.Approximately(first.r, second.r) &&
               Mathf.Approximately(first.g, second.g) &&
               Mathf.Approximately(first.b, second.b) &&
               Mathf.Approximately(first.a, second.a);
    }
}