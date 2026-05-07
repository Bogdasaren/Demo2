using System;

namespace Practice3;

public static class PartnerDiscounts
{
    public static int CalculateDiscount(int totalQuantity)
    {
        if (totalQuantity >= 300001)
        {
            return 15;
        }

        if (totalQuantity >= 50000)
        {
            return 10;
        }

        if (totalQuantity >= 10000)
        {
            return 5;
        }

        return 0;
    }
}

public static class MaterialRules
{
    public static int CalculateMaterial(int productTypeId, int materialTypeId, int productCount, double parameter1, double parameter2)
    {
        if (productTypeId <= 0 || materialTypeId <= 0 || productCount <= 0 || parameter1 <= 0 || parameter2 <= 0)
        {
            return -1;
        }

        using var db = new Data.DbContext();

        var productType = db.ProductTypes.Find(productTypeId);
        var materialType = db.MaterialTypes.Find(materialTypeId);

        if (productType == null || materialType == null)
        {
            return -1;
        }

        var materialPerUnit = (decimal)parameter1 * (decimal)parameter2 * productType.ProductTypeCoefficient;
        var totalMaterial = materialPerUnit * productCount;
        var defectRatio = materialType.DefectPercentage / 100m;

        return (int)Math.Ceiling(totalMaterial + totalMaterial * defectRatio);
    }
}
