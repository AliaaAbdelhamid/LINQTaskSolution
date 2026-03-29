namespace LINQTask
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Q01
            /* Using ProductList, find all products that are in stock AND have a UnitPrice greater than $50.
             * Display ProductName, UnitPrice, and UnitsInStock */

            #endregion

            #region Q02
            /*Get all products in the "Seafood" category that cost less than $25. 
             * Write it in both Method Syntax and Query Syntax.*/
            #endregion

            #region Q03
            /* Get all products within the first 10 items of ProductList that have a UnitPrice above $20.*/
            #endregion

            #region Q04
            /* Create an ArrayList containing: 10, "LINQ", 3.14, true, 42, "CSharp", 99. 
             * Extract only the integer values. 
             * Then Extract only the strings. Print both results.*/

            #endregion

            #region Q05
            /* Project each product into new Format: 
             * ProductName (renamed to Name), Category, and a new boolean property IsExpensive that is true if UnitPrice > $30.*/
            #endregion

            #region Q06
            /* Using CustomerList, Get all customer orders into a single list showing: 
             * CustomerID, OrderID, and Total. 
             * Do this with both syntax [Method Syntax - Query Syntax ] */
            #endregion

            #region Q07
            /* Order all products by UnitPrice ascending. Display ProductName and UnitPrice. */
            #endregion

            #region Q08
            /* Order all products by UnitsInStock descending. 
             * If two products have the same stock, order them by ProductName ascending*/
            #endregion

        }
    }
}
