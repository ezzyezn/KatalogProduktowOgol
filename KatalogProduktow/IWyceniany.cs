using System;
using System.Collections.Generic;
using System.Text;

namespace KatalogProduktow.Core
{
    public interface IWyceniany
    {
        /// <summary>
        /// Interfejs mowi, ze kazda klasa ktora go posiada musi zawierac wlasciwosci "Nazwa" i "Cena"
        /// </summary>
        string Nazwa { get; }
        double Cena { get; }
    }
}
