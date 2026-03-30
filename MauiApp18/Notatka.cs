using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiApp18;

public class Notatka
{
    [PrimaryKey, AutoIncrement]

    public int Id { get; set; }


    public required string Tytul { get; set; }

    public required string Tresc { get; set; }

    public DateTime Datautworzenia { get; set; }
}


