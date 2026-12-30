// Travail réparti : plusieurs fils sous Windows, un seul dans le navigateur (où des ouvriers à part taillent les volumes, voir web/).
using System;
public static class Fils {
#if WEB
    public static void Pour(int a, int b, Action<int> f) { for (int i = a; i < b; i++) f(i); }
#else
    public static void Pour(int a, int b, Action<int> f) { System.Threading.Tasks.Parallel.For(a, b, f); }
#endif
}
