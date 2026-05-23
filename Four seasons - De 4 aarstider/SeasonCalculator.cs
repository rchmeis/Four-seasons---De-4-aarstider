using System;
using System.Collections.Generic;
using System.Text;

namespace Four_seasons___De_4_aarstider
{
    public enum Season{ Vinter, Forår, Sommer, Efterår, Invalid };
    public class SeasonCalculator
    {
        public static Season GetSeason(string month)
        {
            switch (month)
            {
                case "december":
                case "januar":
                case "februar":
                    return Season.Vinter;
                    break;
                case "marts":
                case "april":
                case "maj":
                    return Season.Forår;
                    break;
                case "juni":
                case "juli":
                case "august":
                    return Season.Sommer;
                    break;
                case "september":
                case "oktober":
                case "november":
                    return Season.Efterår;
                    break;
                default:
                    return Season.Invalid;
                    break;                
            }         
            
        }

    }
}
