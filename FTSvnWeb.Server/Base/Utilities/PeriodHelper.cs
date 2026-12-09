using FTSvnWeb.Server.Base.Scoped;
using Main.Dtos;
using Main.Utilities;
using static FTSvnWeb.Server.Shared.Partial.ServerFilter;

namespace FTSvnWeb.Server.Base.Utilities
{
    public record PeriodConfig(
        int year,
        int dayStart,
        int monthStart,
        int isFixEnd,
        TextKeyService? tkey = null
    );
    public static class PeriodHelper
    {
        public static List<PeriodSource> GetPeriodSources(PeriodConfig cfg)
        {
            int year = cfg.year;
            int dayStart = cfg.dayStart;
            int monthStart = cfg.monthStart;
            int isFixEnd = cfg.isFixEnd;
            TextKeyService? tkey = cfg.tkey;

            List<PeriodSource> periodSources = new();
            Dictionary<int, PeriodItem> Items = Functions.Periodlist(year, dayStart, monthStart, isFixEnd);

            //DateTime datecheck = DateTime.Today; Functions.PeriodEnd(DateTime.Today, dayStart);

            year = (year >= 1900 && year <= 10000) ? year : DateTime.Today.Year;

            DateTime firstOfYear = Items[1].DAY_START;
            DateTime lastOfYear = Items[12].DAY_END;

            string ALL_YEAR = (tkey?["ALL_YEAR", "Cả năm"] ?? string.Empty) + " " + year.ToString();
            string FORM_TO = (tkey?["FORM_TO", "Từ...đến"] ?? string.Empty);
            string QYI = (tkey?["QYI", "I"] ?? "I") + " " + year;
            string QYII = (tkey?["QYII", "II"] ?? "II") + " " + year;
            string QYIII = (tkey?["QYIII", "III"] ?? "III") + " " + year;
            string QYIV = (tkey?["QYIV", "IV"] ?? "IV") + " " + year;
            string F_SIX_MONTH = (tkey?["F_SIX_MONTH", "Nửa đầu năm"] ?? "Nửa đầu năm") + " " + year;
            string L_SIX_MONTH = (tkey?["L_SIX_MONTH", "Nửa cuối năm"] ?? "Nửa cuối năm") + " " + year;

            periodSources.Add(new PeriodSource
            {
                ID = 0,
                QNAME = ALL_YEAR,
                FROM_DATE = firstOfYear,
                THRU_DATE = lastOfYear,
                GROUP = "y",
                FROM_MONTH = 1,
                FROM_YEAR = year,
                THRU_MONTH = 12,
                THRU_YEAR = year
            });
            for (int i = 1; i <= 12; i++)
            {
                string key = "MONTH_" + i, name = "Tháng" + i;
                string qname = (tkey?[key, name] ?? name) + " - " + year;
                DateTime firstOfMonth = Items[i].DAY_START;
                DateTime lastOfMonth = Items[i].DAY_END;
                periodSources.Add(new PeriodSource
                {
                    ID = i,
                    QNAME = qname,
                    FROM_DATE = firstOfMonth,
                    THRU_DATE = lastOfMonth,
                    GROUP = "m",
                    FROM_MONTH = i,
                    FROM_YEAR = year,
                    THRU_MONTH = i,
                    THRU_YEAR = year
                });
            }

            DateTime StartFromTo = Functions.ChangeYearSmart(DateTime.Today, year);
            DateTime EndFromTo = Functions.ChangeYearSmart(DateTime.Today, year);
            periodSources.Add(new PeriodSource
            {
                ID = 13,
                QNAME = FORM_TO,
                FROM_DATE = StartFromTo,
                THRU_DATE = EndFromTo,
                GROUP = "d",
                FROM_MONTH = Functions.PeriodMonth(StartFromTo, dayStart),
                FROM_YEAR = Functions.PeriodYear(StartFromTo, dayStart),
                THRU_MONTH = Functions.PeriodMonth(EndFromTo, dayStart),
                THRU_YEAR = Functions.PeriodYear(EndFromTo, dayStart)
            }
            );

            DateTime StartQYI = Items[1].DAY_START;
            DateTime EndQYI = Items[3].DAY_END;
            periodSources.Add(new PeriodSource
            {
                ID = 14,
                QNAME = QYI,
                FROM_DATE = StartQYI,
                THRU_DATE = EndQYI,
                GROUP = "q",
                FROM_MONTH = 1,
                FROM_YEAR = year,
                THRU_MONTH = 3,
                THRU_YEAR = year
            });

            DateTime StartQYII = Items[4].DAY_START;
            DateTime EndQYII = Items[6].DAY_END;
            periodSources.Add(new PeriodSource
            {
                ID = 15,
                QNAME = QYII,
                FROM_DATE = StartQYII,
                THRU_DATE = EndQYII,
                GROUP = "q",
                FROM_MONTH = 4,
                FROM_YEAR = year,
                THRU_MONTH = 6,
                THRU_YEAR = year
            }
            );

            DateTime StartQYIII = Items[7].DAY_START;
            DateTime EndQYIII = Items[9].DAY_END;
            periodSources.Add(new PeriodSource
            {
                ID = 16,
                QNAME = QYIII,
                FROM_DATE = StartQYIII,
                THRU_DATE = EndQYIII,
                GROUP = "q",
                FROM_MONTH = 7,
                FROM_YEAR = year,
                THRU_MONTH = 9,
                THRU_YEAR = year
            }
            );

            DateTime StartQYIV = Items[10].DAY_START;
            DateTime EndQYIV = Items[12].DAY_END;
            periodSources.Add(new PeriodSource
            {
                ID = 17,
                QNAME = QYIV,
                FROM_DATE = StartQYIV,
                THRU_DATE = EndQYIV,
                GROUP = "q",
                FROM_MONTH = 10,
                FROM_YEAR = year,
                THRU_MONTH = 12,
                THRU_YEAR = year
            }
            );

            DateTime StartFSIX = Items[1].DAY_START;
            DateTime EndFSIX = Items[6].DAY_END;
            periodSources.Add(new PeriodSource
            {
                ID = 18,
                QNAME = F_SIX_MONTH,
                FROM_DATE = StartFSIX,
                THRU_DATE = EndFSIX,
                GROUP = "h",
                FROM_MONTH = 1,
                FROM_YEAR = year,
                THRU_MONTH = 6,
                THRU_YEAR = year
            }
            );

            DateTime StartLSIX = Items[7].DAY_START;
            DateTime EndLSIX = Items[12].DAY_END;
            periodSources.Add(new PeriodSource
            {
                ID = 19,
                QNAME = L_SIX_MONTH,
                FROM_DATE = StartLSIX,
                THRU_DATE = EndLSIX,
                GROUP = "h",
                FROM_MONTH = 7,
                FROM_YEAR = year,
                THRU_MONTH = 12,
                THRU_YEAR = year
            }
            );
            return periodSources;
        }
    }
}
