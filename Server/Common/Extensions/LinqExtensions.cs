using System.Linq.Expressions;
using System.Reflection;

namespace Common.Extensions
{
    public static class LinqExtensions
    {
        /// <summary>
        /// 获取属性信息 (已废弃，逻辑移入GetOrderExpression)
        /// </summary>
        private static PropertyInfo GetPropertyInfo(Type objType, string name)
        {
            var properties = objType.GetProperties();
            var matchedProperty = properties.FirstOrDefault(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (matchedProperty == null)
            {
                throw new ArgumentException($"Property '{name}' not found on type '{objType.Name}'");
            }

            return matchedProperty;
        }

        /// <summary>
        /// Lambda表达式，支持嵌套属性（如 User.UserName）
        /// </summary>
        private static LambdaExpression GetOrderExpression(Type objType, string propertyPath)
        {
            var paramExpr = Expression.Parameter(objType, "x");
            Expression expr = paramExpr;
            
            foreach (var propName in propertyPath.Split('.'))
            {
                var propInfo = expr.Type.GetProperties()
                    .FirstOrDefault(p => p.Name.Equals(propName.Trim(), StringComparison.OrdinalIgnoreCase));

                if (propInfo == null)
                    throw new ArgumentException($"Property '{propName}' not found on type '{expr.Type.Name}'");
                
                expr = Expression.Property(expr, propInfo);
            }
            
            return Expression.Lambda(expr, paramExpr);
        }

        /// <summary>
        /// 多个OrderBy用逗号隔开,属性前面带-号表示反序排序，exp:"name,-createtime"
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="query"></param>
        /// <param name="name"></param>
        public static IEnumerable<T> OrderByBatch<T>(this IEnumerable<T> query, string name)
        {
            var index = 0;
            var a = name.Split(',');
            foreach (var item in a)
            {
                var m = index++ > 0 ? "ThenBy" : "OrderBy";
                string fieldName;
                if (item.StartsWith("-"))
                {
                    m += "Descending";
                    fieldName = item.Substring(1);
                }
                else
                {
                    fieldName = item;
                }
                fieldName = fieldName.Trim();

                var expr = GetOrderExpression(typeof(T), fieldName);
                var propType = expr.Body.Type;
                
                var method = typeof(Enumerable).GetMethods().FirstOrDefault(mt => mt.Name == m && mt.GetParameters().Length == 2);
                var genericMethod = method?.MakeGenericMethod(typeof(T), propType);
                if(genericMethod != null)
                {
                    var result = genericMethod?.Invoke(null, new object[] { query, expr.Compile() });
                    if (result != null) query = (IEnumerable<T>)result;
                }
                
            }
            return query;
        }

        /// <summary>
        /// 多个OrderBy用逗号隔开,属性前面带-号表示反序排序，exp:"name,-createtime"
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="query"></param>
        /// <param name="name"></param>
        public static IQueryable<T> OrderByBatch<T>(this IQueryable<T> query, string name)
        {
            var index = 0;
            var a = name.Split(',');
            foreach (var item in a)
            {
                var m = index++ > 0 ? "ThenBy" : "OrderBy";
                string fieldName;
                if (item.StartsWith("-"))
                {
                    m += "Descending";
                    fieldName = item.Substring(1);
                }
                else
                {
                    fieldName = item;
                }
                fieldName = fieldName.Trim();

                var expr = GetOrderExpression(typeof(T), fieldName);
                var propType = expr.Body.Type;

                var method = typeof(Queryable).GetMethods().FirstOrDefault(mt => mt.Name == m && mt.GetParameters().Length == 2);
                var genericMethod = method?.MakeGenericMethod(typeof(T), propType);
                if (genericMethod != null)
                {
                    var result = genericMethod?.Invoke(null, new object?[] { query, expr });
                    if (result != null) query = (IQueryable<T>)result;
                }
            }
            return query;
        }

        /// <summary>
        /// 正序排序单个
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="query"></param>
        /// <param name="name"></param>
        public static IQueryable<T> OrderBy<T>(this IQueryable<T> query, string name)
        {
            var expr = GetOrderExpression(typeof(T), name);
            var propType = expr.Body.Type;

            var method = typeof(Queryable).GetMethods().FirstOrDefault(m => m.Name == "OrderBy" && m.GetParameters().Length == 2);
            var genericMethod = method?.MakeGenericMethod(typeof(T), propType);
            if (genericMethod != null)
            {
                var result = genericMethod?.Invoke(null, new object?[] { query, expr });
                if (result != null) query = (IQueryable<T>)result;
            }
            return query;
        }

        /// <summary>
        /// 正序排序单个（非首个）
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="query"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        public static IQueryable<T> ThenBy<T>(this IQueryable<T> query, string name)
        {
            var expr = GetOrderExpression(typeof(T), name);
            var propType = expr.Body.Type;

            var method = typeof(Queryable).GetMethods().FirstOrDefault(m => m.Name == "ThenBy" && m.GetParameters().Length == 2);
            var genericMethod = method?.MakeGenericMethod(typeof(T), propType);
            if (genericMethod != null)
            {
                var result = genericMethod?.Invoke(null, new object?[] { query, expr });
                if (result != null) query = (IQueryable<T>)result;
            }
            return query;
        }

        /// <summary>
        /// 反序排序单个
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="query"></param>
        /// <param name="name"></param>
        public static IQueryable<T> OrderByDescending<T>(this IQueryable<T> query, string name)
        {
            var expr = GetOrderExpression(typeof(T), name);
            var propType = expr.Body.Type;

            var metMethods = typeof(Queryable).GetMethods();
            var method = metMethods.FirstOrDefault(m => m.Name == "OrderByDescending" && m.GetParameters().Length == 2);
            var genericMethod = method?.MakeGenericMethod(typeof(T), propType);
            if (genericMethod != null)
            {
                var result = genericMethod?.Invoke(null, new object?[] { query, expr });
                if (result != null) query = (IQueryable<T>)result;
            }
            return query;
        }

        /// <summary>
        /// 反序排序单个（非首个）
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="query"></param>
        /// <param name="name"></param>
        public static IQueryable<T> ThenByDescending<T>(this IQueryable<T> query, string name)
        {
            var expr = GetOrderExpression(typeof(T), name);
            var propType = expr.Body.Type;

            var metMethods = typeof(Queryable).GetMethods();
            var method = metMethods.FirstOrDefault(m => m.Name == "ThenByDescending" && m.GetParameters().Length == 2);
            var genericMethod = method?.MakeGenericMethod(typeof(T), propType);
            if (genericMethod != null)
            {
                var result = genericMethod?.Invoke(null, new object?[] { query, expr });
                if (result != null) query = (IQueryable<T>)result;
            }
            return query;
        }
    }
}
