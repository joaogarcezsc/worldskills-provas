using EcoGrid.Billing.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcoGrid.Billing.Services
{
    public class ConsumptionCalculator : IConsumptionCalculator
    {
        public IReadOnlyList<EstablishmentConsumption> Calculate(EnergyPlan plan, IReadOnlyList<MeterReading> readings)
        {
            var consumpiton = new List<EstablishmentConsumption>();

            if(plan != null && plan.Meters != null)
            {
                var metersConsumption = new Dictionary<string, int>();
                foreach (var meter in plan.Meters)
                {
                    if (!metersConsumption.ContainsKey(meter.EstablishmentId))
                    {
                        metersConsumption.Add(meter.EstablishmentId, 0);
                    }
                    if (readings != null && readings.Count > 0)
                    {
                        int max = 0;
                        int min = 0;
                        int count = 0;
                        foreach (var reading in readings)
                        {
                            if (reading != null && reading.TotalKwh >= 0)
                            {
                                if (reading.MeterId == meter.Id)
                                {
                                    count++;
                                    if (count == 1)
                                    {
                                        max = reading.TotalKwh;
                                        min = reading.TotalKwh;
                                    }
                                    else
                                    {
                                        if (reading.TotalKwh > max)
                                        {
                                            max = reading.TotalKwh;
                                        }
                                        if (reading.TotalKwh < min)
                                        {
                                            min = reading.TotalKwh;
                                        }
                                    }
                                }
                            }
                        }
                        metersConsumption[meter.EstablishmentId] += max - min;
                    }
                }

                var tempConsumption = new Dictionary<string, int>();
                foreach (var meter in metersConsumption)
                {
                    int estabilishmentSum = 0;
                    if (!tempConsumption.ContainsKey(meter.Key))
                    {
                        foreach (var meterSum in metersConsumption)
                        {
                            if (meter.Key == meterSum.Key)
                            {
                                estabilishmentSum += meterSum.Value;
                            }
                        }
                        tempConsumption.Add(meter.Key, estabilishmentSum);
                    }
                }

                foreach (var consum in tempConsumption)
                {
                    consumpiton.Add(new EstablishmentConsumption(consum.Key, consum.Value));
                }
            }

            return consumpiton;
        }
    }
}
