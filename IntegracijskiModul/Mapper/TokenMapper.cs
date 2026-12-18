using IntegracijskiModul.BLModels;
using IntegracijskiModul.Modeli;

namespace IntegracijskiModul.Mapper
{
    public static class TokenMapper
    {
        // Iz modela u BL model
        public static IEnumerable<BLTokens> FromModelToBLModel(IEnumerable<Tokens> mt)
            => mt.Select(t => FromModelToBLModel(t));

        private static BLTokens FromModelToBLModel(Tokens t)
        {
            return new BLTokens
            {
                Token = t.Token,
                RefreshToken = t.RefreshToken
            };
        }

        // obrnuto
        public static IEnumerable<Tokens> FromBLModelToModel(IEnumerable<BLTokens> blt)
            => blt.Select(c => FromBLModelToModel(c));

        private static Tokens FromBLModelToModel(BLTokens c)
        {
            return new Tokens
            {
                Token = c.Token,
                RefreshToken = c.RefreshToken
            };
        }
    }
}
