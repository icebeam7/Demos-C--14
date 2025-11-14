public struct Matrix2x2
{
    public double M11, M12, M21, M22;

    public Matrix2x2(double m11, double m12, double m21, double m22)
        => (M11, M12, M21, M22) = (m11, m12, m21, m22);
}

public static class MatrixExtensions
{
    extension(Matrix2x2 m)
    {
        // Propiedad de instancia
        public double Determinant => m.M11 * m.M22 - m.M12 * m.M21;

        // Método de instancia
        public Matrix2x2 Transpose() => new Matrix2x2(m.M11, m.M21, m.M12, m.M22);

        // Operador de instancia (definido por el usuario)
        public static Matrix2x2 operator +(Matrix2x2 a, Matrix2x2 b)
            => new Matrix2x2(a.M11 + b.M11, a.M12 + b.M12,
                             a.M21 + b.M21, a.M22 + b.M22);
    }

    extension(Matrix2x2)  // bloque estático para miembros de tipo
    {
        // Método estático
        public static Matrix2x2 Identity => new Matrix2x2(1, 0, 0, 1);
    }
}
