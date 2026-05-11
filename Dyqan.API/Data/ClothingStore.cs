namespace Dyqan.API;

public static class ClothingStore
{
    private static readonly List<Clothing> Items =
    [
        new Clothing { Id = 1, Emri = "Bluzë e bardhë", Brandi = "Zara", Madhesia = "M", Cmimi = 1500, Kategoria = "Bluza", NeStoq = true },
        new Clothing { Id = 2, Emri = "Xhinse klasike", Brandi = "Levi's", Madhesia = "32", Cmimi = 3200, Kategoria = "Pantallona", NeStoq = true },
        new Clothing { Id = 3, Emri = "Jakete dimri", Brandi = "H&M", Madhesia = "L", Cmimi = 4500, Kategoria = "Jakete", NeStoq = false },
        new Clothing { Id = 4, Emri = "Këpucë sporti", Brandi = "Nike", Madhesia = "42", Cmimi = 6000, Kategoria = "Këpucë", NeStoq = true },
    ];

    public static IEnumerable<Clothing> GetAll() => Items;

    public static Clothing? GetById(int id) => Items.FirstOrDefault(c => c.Id == id);

    public static Clothing Add(Clothing clothing)
    {
        clothing.Id = Random.Shared.Next(1000, 9999);
        Items.Add(clothing);
        return clothing;
    }

    public static bool Update(int id, Clothing clothing)
    {
        var existing = Items.FirstOrDefault(c => c.Id == id);
        if (existing is null) return false;

        existing.Emri = clothing.Emri;
        existing.Brandi = clothing.Brandi;
        existing.Madhesia = clothing.Madhesia;
        existing.Cmimi = clothing.Cmimi;
        existing.Kategoria = clothing.Kategoria;
        existing.NeStoq = clothing.NeStoq;
        return true;
    }

    public static bool Delete(int id)
    {
        var existing = Items.FirstOrDefault(c => c.Id == id);
        if (existing is null) return false;

        Items.Remove(existing);
        return true;
    }
}
