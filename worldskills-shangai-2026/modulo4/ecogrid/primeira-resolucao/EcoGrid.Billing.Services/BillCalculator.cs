using EcoGrid.Billing.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcoGrid.Billing.Services
{
    public class BillCalculator : IBillCalculator
    {
        public IReadOnlyList<EnergyBill> Calculate(EnergyPlan plan, IReadOnlyList<EstablishmentConsumption> consumption)
        {
            var energyBills = new List<EnergyBill>();

            if(consumption != null && consumption.Count > 0)
            {
                foreach (var consum in consumption)
                {
                    int consumkWh = consum.Kwh;
                    if (consumkWh < 0)
                    {
                        consumkWh = 0;
                    }
                    if (plan != null && plan.Bands != null && plan.Bands.Count > 0)
                    {
                        int sobrou = consumkWh;
                        int limiteAnterior = 0;
                        decimal total = 0;
                        var kwhByBand = new List<int>();

                        foreach (var band in plan.Bands)
                        {
                            int guardei = sobrou;

                            if (band.UpToKwh != null)
                            {
                                int cabem = band.UpToKwh.Value - limiteAnterior;
                                if (guardei > cabem)
                                {
                                    guardei = cabem;
                                }
                                limiteAnterior = band.UpToKwh.Value;
                            }

                            kwhByBand.Add(guardei);
                            total += guardei * band.PricePerKwh;
                            sobrou -= guardei;
                        }
                        total = Math.Round(total, 0, MidpointRounding.AwayFromZero);
                        energyBills.Add(new EnergyBill(consum.EstablishmentId, total, kwhByBand));
                    }
                    else
                    {
                        energyBills.Add(new EnergyBill(consum.EstablishmentId, 0, new List<int>()));
                    }
                }
            }

            return energyBills;
        }
    }
}
