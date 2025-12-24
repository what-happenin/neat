using IdGen;

namespace Common.Infrastructure.Id
{
    public static class Snowflake
    {
        private static readonly IdGenerator _generator = new IdGenerator(1);

        public static long Next()
        {
            return _generator.CreateId();
        }
    }
}
