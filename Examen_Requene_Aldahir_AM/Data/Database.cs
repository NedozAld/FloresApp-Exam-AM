using Examen_Requene_Aldahir_AM.Models;
using SQLite;

namespace Examen_Requene_Aldahir_AM.Data;

public class Database
{
    private readonly SQLiteAsyncConnection _db;
    private bool _inicializada;

    public Database(string rutaBd)
    {
        _db = new SQLiteAsyncConnection(rutaBd,
            SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);
    }

    // Crea las 3 tablas y carga el catálogo de variedades la primera vez
    private async Task Init()
    {
        if (_inicializada) return;

        await _db.CreateTableAsync<Variedad>();
        await _db.CreateTableAsync<Caja>();
        await _db.CreateTableAsync<Bonche>();

        if (await _db.Table<Variedad>().CountAsync() == 0)
        {
            await _db.InsertAllAsync(new List<Variedad>
            {
                new() { Nombre = "Freedom",      Color = "Rojo",    LongitudMinCm = 40, LongitudMaxCm = 90 },
                new() { Nombre = "Explorer",     Color = "Rojo",    LongitudMinCm = 50, LongitudMaxCm = 100 },
                new() { Nombre = "Mondial",      Color = "Blanco",  LongitudMinCm = 40, LongitudMaxCm = 80 },
                new() { Nombre = "Vendela",      Color = "Crema",   LongitudMinCm = 40, LongitudMaxCm = 70 },
                new() { Nombre = "Pink Floyd",   Color = "Fucsia",  LongitudMinCm = 50, LongitudMaxCm = 90 },
                new() { Nombre = "Free Spirit",  Color = "Coral",   LongitudMinCm = 40, LongitudMaxCm = 70 },
            });
        }

        _inicializada = true;
    }

    // ---------------- VARIEDADES ----------------
    public async Task<List<Variedad>> GetVariedadesAsync()
    {
        await Init();
        return await _db.Table<Variedad>().OrderBy(v => v.Nombre).ToListAsync();
    }

    // ---------------- CAJAS ----------------
    public async Task<List<Caja>> GetCajasAsync()
    {
        await Init();
        return await _db.Table<Caja>().OrderByDescending(c => c.Id).ToListAsync();
    }

    public async Task<Caja?> GetCajaAsync(int id)
    {
        await Init();
        return await _db.Table<Caja>().Where(c => c.Id == id).FirstOrDefaultAsync();
    }

    public async Task<bool> ExisteCodigoAsync(string codigo, int idExcluir)
    {
        await Init();
        return await _db.Table<Caja>()
            .Where(c => c.CodigoEtiqueta == codigo && c.Id != idExcluir)
            .CountAsync() > 0;
    }

    public async Task<int> SaveCajaAsync(Caja caja)
    {
        await Init();
        return caja.Id == 0 ? await _db.InsertAsync(caja) : await _db.UpdateAsync(caja);
    }

    public async Task DeleteCajaAsync(Caja caja)
    {
        await Init();
        await _db.ExecuteAsync("DELETE FROM Bonche WHERE CajaId = ?", caja.Id);
        await _db.DeleteAsync(caja);
    }

    // ---------------- BONCHES ----------------
    public async Task<List<Bonche>> GetBonchesAsync(int cajaId)
    {
        await Init();
        var lista = await _db.Table<Bonche>().Where(b => b.CajaId == cajaId).ToListAsync();
        await CompletarNombreVariedad(lista);
        return lista;
    }

    public async Task<List<Bonche>> GetRechazadosAsync()
    {
        await Init();
        var lista = await _db.Table<Bonche>().Where(b => b.Rechazado == true).ToListAsync();
        await CompletarNombreVariedad(lista);
        return lista;
    }

    public async Task<int> SaveBoncheAsync(Bonche bonche)
    {
        await Init();
        return bonche.Id == 0 ? await _db.InsertAsync(bonche) : await _db.UpdateAsync(bonche);
    }

    public async Task<int> DeleteBoncheAsync(Bonche bonche)
    {
        await Init();
        return await _db.DeleteAsync(bonche);
    }

    private async Task CompletarNombreVariedad(List<Bonche> lista)
    {
        var variedades = (await _db.Table<Variedad>().ToListAsync()).ToDictionary(v => v.Id, v => v.Nombre);
        foreach (var b in lista)
            b.VariedadNombre = variedades.TryGetValue(b.VariedadId, out var nombre) ? nombre : "?";
    }
}
