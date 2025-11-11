using System.Collections.Generic;
using System;
using Capaentidad3;
namespace CapaBase3
{
    public class TipoMedicamentoB
    {
        public List<TipoMedicamentoE> listarMedicina()
        {
            List<TipoMedicamentoE> lista = new List<TipoMedicamentoE>();

            lista.Add(new TipoMedicamentoE { IdTipoMedicamento = 1,
                Nombre = "Analgésicos",
                descripcion = "Medicamentos para aliviar el dolor." });
            lista.Add(new TipoMedicamentoE  
                {
                IdTipoMedicamento = 2,
                Nombre = "Antibióticos",
                descripcion = "Medicamentos para combatir infecciones bacterianas."
            });
            return lista;
        }

    }
}
