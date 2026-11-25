using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace EmptyAPI.CustomConstraints
{
    public class MonthCustomConstraint : IRouteConstraint
    {
        public bool Match(
            HttpContext? httpContext, 
            IRouter? route, 
            string routeKey, 
            RouteValueDictionary values, 
            RouteDirection routeDirection)
        {
            // check if the value exists
            if (!values.ContainsKey(routeKey)){
                return false; //not a match
            }

            Regex regex = new Regex($"^(apr|jul|oct|jan)$");
            string? monthValue = Convert.ToString(values[routeKey]);
            if (regex.IsMatch(monthValue))
            {
                return true; // it's a match
            }
            return false; // not a match
        }
    }
}