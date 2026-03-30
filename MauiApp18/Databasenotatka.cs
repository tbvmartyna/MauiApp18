using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiApp18;

public class Databasenotatka
{
    SQLiteAsyncConnection? database;

    async Task Init ()
    {
        if (database is not null)
            return;
;


    }
    public async Task<int> ZapiszNotatkeAsync(Notatka notatka)
    {
        await Init();

        if(notatka.Id != 0)
        {
#pragma warning disable CS8602 // Wyłuskanie odwołania, które może mieć wartość null.
            return await database.UpdateAsync(notatka);
#pragma warning restore CS8602 // Wyłuskanie odwołania, które może mieć wartość null.
        }
        else
        {
#pragma warning disable CS8602 // Wyłuskanie odwołania, które może mieć wartość null.
            return await database.InsertAsync(notatka);
#pragma warning restore CS8602 // Wyłuskanie odwołania, które może mieć wartość null.
        }
    }


    public async Task<int> UsunNotatkeAsync(Notatka notatka)
    {
        await Init();
#pragma warning disable CS8602 // Wyłuskanie odwołania, które może mieć wartość null.
        return await database.DeleteAsync(notatka);
#pragma warning restore CS8602 // Wyłuskanie odwołania, które może mieć wartość null.
    }
}

internal class Contants
{
    public static bool Flags { get; internal set; }
}