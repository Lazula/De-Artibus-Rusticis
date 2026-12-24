using System.Collections.Generic;
using System.Linq;
using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.API.Util;
using Vintagestory.GameContent;

namespace DeArtibusRusticis;

public class DeArtibusRusticisRecipeNames : VanillaCookingRecipeNames
{
    protected override string GetNameForMergedIngredients(IWorldAccessor worldForResolve, CookingRecipe recipe, Vintagestory.API.Datastructures.OrderedDictionary<ItemStack, int> quantitiesByStack)
    {
        string recipeCode = recipe.Code!;

        switch (recipeCode)
        {
            case "mashmeal":
                {
                    List<string> MainIngredientNames = [];
                    string MainIngredientFormat = "{0}";
                    CookingRecipeIngredient? ingred = null;
                    int max = 0;

                    foreach ((ItemStack stack, int quantity) in quantitiesByStack)
                    {
                        ingred = recipe.GetIngrendientFor(stack);
                        if (ingred?.Code == "vegetable")
                        {
                            MainIngredientNames.Add(ingredientName(stack));

                            max += quantity;
                        }
                    }

                    if (MainIngredientNames.Count == 2) MainIngredientFormat = "multi-main-ingredients-format";

                    string MealFormat = getMaxMealFormat("meal", recipeCode, max);
                    MealFormat = Lang.Get(MealFormat, getMainIngredientsString(MainIngredientNames, MainIngredientFormat));

                    return MealFormat.Trim().UcFirst();
                }
            case "poachmeal":
                {
                    List<string> MainIngredientNames = [];
                    List<string> ExtraIngredientNames = [];
                    int typesOfGreen = quantitiesByStack.Count(val => recipe.GetIngrendientFor(val.Key)?.Code == "poachedlettuce");

                    int max = 0;

                    foreach ((ItemStack stack, int quantity) in quantitiesByStack)
                    {
                        string itemName;

                        if (recipe.GetIngrendientFor(stack) is not CookingRecipeIngredient ingred) continue;

                        if (ingred.Code == "alcohol") continue;

                        if (ingred.Code == "poachedlettuce")
                        {
                            if (typesOfGreen < 3)
                            {
                                if (MainIngredientNames.Count < 2)
                                {
                                    itemName = getMainIngredientName(stack, recipeCode, MainIngredientNames.Count > 0);
                                    if (!MainIngredientNames.Contains(itemName)) MainIngredientNames.Add(itemName);
                                }
                            }
                            else
                            {
                                itemName = ingredientName(stack);
                                if (!MainIngredientNames.Contains(itemName)) MainIngredientNames.Add(itemName);
                            }

                            max += quantity;
                            continue;
                        }

                        itemName = ingredientName(stack, EnumIngredientNameType.InsturmentalCase);
                        if (!ExtraIngredientNames.Contains(itemName)) ExtraIngredientNames.Add(itemName);
                    }

                    string MainIngredientFormat = $"meal-poachmeal-{MainIngredientNames.Count}-main-format";
                    string ExtraIngredientsFormat = "meal-adds-generic";

                    string MealFormat = getMaxMealFormat("meal", recipeCode, typesOfGreen);
                    MealFormat = Lang.Get(MealFormat, getMainIngredientsString(MainIngredientNames, MainIngredientFormat), getMealAddsString(ExtraIngredientsFormat, ExtraIngredientNames));

                    return MealFormat.Trim().UcFirst();
                }
        }

        return Lang.Get("unknown");
    }
}
