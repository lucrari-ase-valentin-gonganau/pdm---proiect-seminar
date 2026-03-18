using System;
using System.Collections.Generic;
using System.Text;
using PontajApp.Models;
using SQLite;


namespace PontajApp.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection? _database;
        private const string DbName = "pontaj.db3";


        private async Task<SQLiteAsyncConnection> GetDatabaseAsync()
        {
            if (_database is not null)
                return _database;

            var dbPath = Path.Combine(FileSystem.AppDataDirectory, DbName);
            _database = new SQLiteAsyncConnection(dbPath,
                SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);

            await _database.CreateTableAsync<Angajat>();
            await _database.CreateTableAsync<Pontaj>();

            // Seed date demo daca e prima rulare
            if (await _database.Table<Angajat>().CountAsync() == 0)
                await SeedDemoDataAsync();

            return _database;
        }


        private async Task SeedDemoDataAsync()
        {
            var db = await GetDatabaseAsync();
            var angajati = new List<Angajat>
                {
                    new() { Nume = "Popescu", Prenume = "Ion", Departament = "IT", Functie = "Developer", Email = "ion.popescu@firma.ro", DataAngajare = new DateTime(2022, 1, 15) },
                    new() { Nume = "Ionescu", Prenume = "Maria", Departament = "HR", Functie = "Specialist HR", Email = "maria.ionescu@firma.ro", DataAngajare = new DateTime(2021, 6, 1) },
                    new() { Nume = "Georgescu", Prenume = "Andrei", Departament = "IT", Functie = "DevOps", Email = "andrei.georgescu@firma.ro", DataAngajare = new DateTime(2023, 3, 20) },
                };
            await db.InsertAllAsync(angajati);

            // Pontaje demo pentru ultimele 5 zile
            var rand = new Random();
            foreach (var ang in angajati)
            {
                for (int i = 4; i >= 0; i--)
                {
                    var data = DateTime.Today.AddDays(-i);
                    if (data.DayOfWeek != DayOfWeek.Saturday && data.DayOfWeek != DayOfWeek.Sunday)
                    {
                        var ora_in = new TimeSpan(8, rand.Next(0, 30), 0);
                        var ora_out = new TimeSpan(17, rand.Next(0, 59), 0);
                        await db.InsertAsync(new Pontaj
                        {
                            AngajatId = ang.Id,
                            Data = data,
                            OraIntrare = ora_in,
                            OraIesire = ora_out,
                            TipZi = "Normal"
                        });
                    }
                }
            }
        }


        // ANGAJATI
        public async Task<List<Angajat>> GetAngajatiAsync() =>
            await (await GetDatabaseAsync()).Table<Angajat>().ToListAsync();

        public async Task<Angajat?> GetAngajatAsync(int id) =>
            await (await GetDatabaseAsync()).FindAsync<Angajat>(id);

        public async Task<int> SaveAngajatAsync(Angajat angajat)
        {
            var db = await GetDatabaseAsync();
            if (angajat.Id == 0)
                return await db.InsertAsync(angajat);
            return await db.UpdateAsync(angajat);
        }

        public async Task<int> DeleteAngajatAsync(Angajat angajat) =>
            await (await GetDatabaseAsync()).DeleteAsync(angajat);

        // PONTAJE
        public async Task<List<Pontaj>> GetPontajeAsync() =>
            await (await GetDatabaseAsync()).Table<Pontaj>().ToListAsync();

        public async Task<List<Pontaj>> GetPontajePentruAngajatAsync(int angajatId) =>
            await (await GetDatabaseAsync()).Table<Pontaj>()
                .Where(p => p.AngajatId == angajatId)
                .OrderByDescending(p => p.Data)
                .ToListAsync();

        public async Task<List<Pontaj>> GetPontajePentruLunaAsync(int luna, int an)
        {
            var startDate = new DateTime(an, luna, 1);
            var endDate = startDate.AddMonths(1);
            
            return await (await GetDatabaseAsync()).Table<Pontaj>()
                .Where(p => p.Data >= startDate && p.Data < endDate)
                .ToListAsync();
        }

        public async Task<Pontaj?> GetPontajZiAngajatAsync(int angajatId, DateTime data)
        {
            var db = await GetDatabaseAsync();
            var pontaje = await db.Table<Pontaj>()
                .Where(p => p.AngajatId == angajatId)
                .ToListAsync();
            return pontaje.FirstOrDefault(p => p.Data.Date == data.Date);
        }

        public async Task<int> SavePontajAsync(Pontaj pontaj)
        {
            var db = await GetDatabaseAsync();
            if (pontaj.Id == 0)
                return await db.InsertAsync(pontaj);
            return await db.UpdateAsync(pontaj);
        }

        public async Task<int> DeletePontajAsync(Pontaj pontaj) =>
            await (await GetDatabaseAsync()).DeleteAsync(pontaj);

        // SETARI

    }
}
