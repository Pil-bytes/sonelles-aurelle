// Accès OpenGL 3.3 sans bibliothèque externe, maths, programmes et tampons.
using System; using System.Collections.Generic; using System.Drawing; using System.Reflection; using System.Runtime.InteropServices; using System.Text;

public struct V3 {
    public float X, Y, Z; public V3(float x, float y, float z) { X = x; Y = y; Z = z; }
    public static V3 operator +(V3 a, V3 b) { return new V3(a.X + b.X, a.Y + b.Y, a.Z + b.Z); } public static V3 operator -(V3 a, V3 b) { return new V3(a.X - b.X, a.Y - b.Y, a.Z - b.Z); }
    public static V3 operator *(V3 a, float k) { return new V3(a.X * k, a.Y * k, a.Z * k); } public static V3 operator *(V3 a, V3 b) { return new V3(a.X * b.X, a.Y * b.Y, a.Z * b.Z); }
    public float Dot(V3 b) { return X * b.X + Y * b.Y + Z * b.Z; } public float Lg { get { return (float)Math.Sqrt(X * X + Y * Y + Z * Z); } }
    public V3 Norm() { float l = Lg; return l < 1e-7f ? new V3(0, 1, 0) : this * (1 / l); }
    public V3 Cross(V3 b) { return new V3(Y * b.Z - Z * b.Y, Z * b.X - X * b.Z, X * b.Y - Y * b.X); }
    public static V3 Mix(V3 a, V3 b, float t) { return a + (b - a) * t; }
}
public static class Mat { // matrices colonne, 16 flottants
    public static float[] Mul(float[] a, float[] b) { float[] r = new float[16]; for (int c = 0; c < 4; c++) for (int l = 0; l < 4; l++) { float s = 0; for (int k = 0; k < 4; k++) s += a[k * 4 + l] * b[c * 4 + k]; r[c * 4 + l] = s; } return r; }
    public static float[] Persp(float fov, float asp, float n, float f) { float t = 1 / (float)Math.Tan(fov / 2); float[] m = new float[16]; m[0] = t / asp; m[5] = t; m[10] = (f + n) / (n - f); m[11] = -1; m[14] = 2 * f * n / (n - f); return m; }
    public static float[] Ortho(float r, float n, float f) { float[] m = new float[16]; m[0] = m[5] = 1 / r; m[10] = -2 / (f - n); m[14] = -(f + n) / (f - n); m[15] = 1; return m; }
    public static float[] Vue(V3 o, V3 c) { V3 f = (c - o).Norm(), s = f.Cross(new V3(0, 1, 0)).Norm(), u = s.Cross(f); return new float[] { s.X, u.X, -f.X, 0, s.Y, u.Y, -f.Y, 0, s.Z, u.Z, -f.Z, 0, -s.Dot(o), -u.Dot(o), f.Dot(o), 1 }; }
    public static float[] Modele(V3 p, float ry, float e) { return Modele(p, ry, new V3(e, e, e)); }
    public static float[] Modele(V3 p, float ry, V3 e) { float c = (float)Math.Cos(ry), s = (float)Math.Sin(ry); return new float[] { c * e.X, 0, -s * e.X, 0, 0, e.Y, 0, 0, s * e.Z, 0, c * e.Z, 0, p.X, p.Y, p.Z, 1 }; }
}

#if !WEB
public static class GL {
    const string O = "opengl32.dll";
    [DllImport(O)] public static extern void glClear(int m); [DllImport(O)] public static extern void glFinish(); [DllImport(O)] public static extern void glClearColor(float r, float g, float b, float a); [DllImport(O)] public static extern void glEnable(int c); [DllImport(O)] public static extern void glDisable(int c);
    [DllImport(O)] public static extern void glViewport(int x, int y, int w, int h); [DllImport(O)] public static extern void glScissor(int x, int y, int w, int h); [DllImport(O)] public static extern void glBlendFunc(int a, int b); [DllImport(O)] public static extern void glDepthMask(bool b); [DllImport(O)] public static extern void glDepthFunc(int f); [DllImport(O)] public static extern void glCullFace(int f);
    [DllImport(O)] public static extern void glGenTextures(int n, out int t); [DllImport(O)] public static extern void glDeleteTextures(int n, ref int t); [DllImport(O)] public static extern void glBindTexture(int t, int id); [DllImport(O)] public static extern void glTexParameteri(int t, int p, int v); [DllImport(O)] public static extern void glTexParameterfv(int t, int p, float[] v);
    [DllImport(O)] public static extern void glTexImage2D(int t, int l, int i, int w, int h, int b, int f, int ty, IntPtr d); [DllImport(O)] public static extern void glTexSubImage2D(int t, int l, int x, int y, int w, int h, int f, int ty, IntPtr d);
    [DllImport(O)] public static extern void glDrawArrays(int m, int f, int n); [DllImport(O)] public static extern void glDrawElements(int m, int n, int t, IntPtr o); [DllImport(O)] public static extern void glReadPixels(int x, int y, int w, int h, int f, int t, IntPtr d); [DllImport(O)] public static extern int glGetError(); [DllImport(O)] public static extern IntPtr glGetString(int n); [DllImport(O)] public static extern void glPolygonOffset(float a, float b); [DllImport(O)] public static extern void glDrawBuffer(int b); [DllImport(O)] public static extern void glReadBuffer(int b); [DllImport(O)] public static extern void glPixelStorei(int p, int v);
    [DllImport(O)] static extern IntPtr wglCreateContext(IntPtr dc); [DllImport(O)] static extern bool wglMakeCurrent(IntPtr dc, IntPtr rc); [DllImport(O)] static extern IntPtr wglGetProcAddress(string n);
    [StructLayout(LayoutKind.Sequential)] struct Pfd { public short Size, Ver; public int Flags; public byte Type, Bits, r1, r2, g1, g2, b1, b2, a1, a2, ac, ar, ag, ab, aa, Depth, Stencil, aux, lt, res; public int lm, vm, dm; }
    [DllImport("gdi32.dll")] static extern int ChoosePixelFormat(IntPtr dc, ref Pfd p); [DllImport("gdi32.dll")] static extern bool SetPixelFormat(IntPtr dc, int f, ref Pfd p); [DllImport("gdi32.dll")] public static extern bool SwapBuffers(IntPtr dc); [DllImport("user32.dll")] static extern IntPtr GetDC(IntPtr h);

    public delegate int DCreate(int t); public delegate int DCreate0(); public delegate void DSource(int s, int n, string[] c, int[] l); public delegate void D1(int a); public delegate void D2(int a, int b); public delegate void DGet(int o, int p, out int v); public delegate void DLog(int o, int n, out int l, StringBuilder s); public delegate int DLoc(int p, string n); public delegate void DBindLoc(int p, int i, string n);
    public delegate void U1i(int l, int v); public delegate void U1f(int l, float v); public delegate void U3f(int l, float a, float b, float c); public delegate void U4f(int l, float a, float b, float c, float d); public delegate void UM(int l, int n, bool t, float[] m); public delegate void DGen(int n, out int id); public delegate void DDel(int n, ref int id); public delegate void DData(int t, IntPtr n, IntPtr d, int u); public delegate void DAttr(int i, int n, int t, bool nz, int s, IntPtr o);
    public delegate void DFTex(int t, int a, int tt, int x, int l); public delegate int DStat(int t); public delegate void DRbs(int t, int s, int f, int w, int h); public delegate void DTms(int t, int n, int i, int w, int h, bool fixe); public static DTms glTexImage2DMultisample; public delegate void DFrb(int t, int a, int rt, int r); public delegate void DBlit(int a, int b, int c, int d, int e, int f, int g, int h, int m, int fl); public delegate void DInst(int m, int n, int t, IntPtr o, int c); public delegate int DSwap(int i); public delegate void DTex3(int t, int l, int i, int w, int h, int d, int b, int f, int ty, IntPtr p);
    public static DCreate glCreateShader; public static DCreate0 glCreateProgram; public static DSource glShaderSource; public static D1 glCompileShader, glLinkProgram, glUseProgram, glBindVertexArray, glEnableVertexAttribArray, glActiveTexture; public static D2 glAttachShader, glBindBuffer, glBindFramebuffer, glBindRenderbuffer, glVertexAttribDivisor; public static DGet glGetShaderiv, glGetProgramiv; public static DLog glGetShaderInfoLog, glGetProgramInfoLog; public static DLoc glGetUniformLocation; public static DBindLoc glBindAttribLocation;
    public static U1i glUniform1i; public static U1f glUniform1f; public static U3f glUniform3f; public static U4f glUniform4f; public static UM glUniformMatrix4fv; public static DGen glGenBuffers, glGenVertexArrays, glGenFramebuffers, glGenRenderbuffers; public static DDel glDeleteBuffers, glDeleteVertexArrays, glDeleteFramebuffers, glDeleteRenderbuffers; public static DData glBufferData; public static DAttr glVertexAttribPointer; public static DFTex glFramebufferTexture2D; public static DStat glCheckFramebufferStatus; public static DRbs glRenderbufferStorageMultisample; public static DFrb glFramebufferRenderbuffer; public static DBlit glBlitFramebuffer; public static DInst glDrawElementsInstanced;
    public static DTex3 glTexImage3D; public static D1 glGenerateMipmap; static DSwap wglSwapIntervalEXT; public static IntPtr Dc; public static string Carte;

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] static extern IntPtr LoadLibrary(string f); public static bool Economie;
    public static void Creer(IntPtr hwnd) {
        /* portables à deux cartes graphiques : charger ce fichier du pilote NVIDIA avant OpenGL choisit la carte puissante ; absent, il ne se passe rien */ if (!Economie) LoadLibrary("nvapi64.dll");
        Dc = GetDC(hwnd); Pfd p = new Pfd(); p.Size = (short)Marshal.SizeOf(typeof(Pfd)); p.Ver = 1; p.Flags = 4 | 32 | 1; p.Bits = 32; p.Depth = 24; p.Stencil = 8;
        SetPixelFormat(Dc, ChoosePixelFormat(Dc, ref p), ref p); IntPtr rc = wglCreateContext(Dc); if (rc == IntPtr.Zero || !wglMakeCurrent(Dc, rc)) throw new Exception("La carte graphique refuse OpenGL.");
        Carte = Marshal.PtrToStringAnsi(glGetString(0x1F01)) + " / " + Marshal.PtrToStringAnsi(glGetString(0x1F02));
        foreach (FieldInfo f in typeof(GL).GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)) if (typeof(Delegate).IsAssignableFrom(f.FieldType)) { IntPtr a = wglGetProcAddress(f.Name); if (a.ToInt64() > 3 || a.ToInt64() < -1) f.SetValue(null, Marshal.GetDelegateForFunctionPointer(a, f.FieldType)); else if (f.Name[0] == 'g') throw new Exception("OpenGL 3.3 requis : " + f.Name + " manque sur " + Carte); }
        if (wglSwapIntervalEXT != null) wglSwapIntervalEXT(1);
    }
}

#endif
public class Prog {
    public int Id; readonly Dictionary<string, int> loc = new Dictionary<string, int>();
    public Prog(string vs, string fs) {
#if WEB
        const string TETE = "#version 300 es\nprecision highp float; precision highp int; precision highp sampler2D; precision highp sampler2DArray; precision highp sampler2DShadow;\n"; Id = GL.glCreateProgram(); GL.glAttachShader(Id, GL.Ombrage(0x8B31, TETE + vs)); GL.glAttachShader(Id, GL.Ombrage(0x8B30, TETE + fs));
#else
        Id = GL.glCreateProgram(); foreach (int t in new int[] { 0x8B31, 0x8B30 }) { int s = GL.glCreateShader(t), ok; string src = "#version 330\n" + (t == 0x8B31 ? vs : fs); GL.glShaderSource(s, 1, new string[] { src }, new int[] { Encoding.ASCII.GetByteCount(src) }); GL.glCompileShader(s); GL.glGetShaderiv(s, 0x8B81, out ok); if (ok == 0) { StringBuilder b = new StringBuilder(4000); int n; GL.glGetShaderInfoLog(s, 4000, out n, b); throw new Exception("Shader : " + b); } GL.glAttachShader(Id, s); }
#endif
        string[] at = { "aPos", "aNor", "aCol", "aAnim", "iPos", "iVar", "aMat", "aOs" }; for (int i = 0; i < 8; i++) GL.glBindAttribLocation(Id, i, at[i]);
#if WEB
        GL.Lier(Id);
#else
        int l; GL.glLinkProgram(Id); GL.glGetProgramiv(Id, 0x8B82, out l); if (l == 0) { StringBuilder b = new StringBuilder(4000); int n; GL.glGetProgramInfoLog(Id, 4000, out n, b); throw new Exception("Liaison : " + b); }
#endif
    }
    int L(string n) { int v; if (!loc.TryGetValue(n, out v)) loc[n] = v = GL.glGetUniformLocation(Id, n); return v; }
    public void Util() { GL.glUseProgram(Id); } public void I(string n, int v) { GL.glUniform1i(L(n), v); } public void F(string n, float v) { GL.glUniform1f(L(n), v); } public void V(string n, V3 v) { GL.glUniform3f(L(n), v.X, v.Y, v.Z); } public void V4(string n, float a, float b, float c, float d) { GL.glUniform4f(L(n), a, b, c, d); } public void Ms(string n, float[] m) { GL.glUniformMatrix4fv(L(n), m.Length / 16, false, m); } public void M(string n, float[] m) { GL.glUniformMatrix4fv(L(n), 1, false, m); }
}

[StructLayout(LayoutKind.Sequential)] public struct Som { public V3 P, N; public uint C; public V3 A; /* matière : métal, brillance, force, couche + 1 */ public uint M; /* os 1, os 2, part du second */ public uint B; }

/// Maillage envoyé à la carte graphique, éventuellement répété (instances).
public class Mesh {
    int vao, vb, ib, inst, n, ni; public V3 Min, Max; public Squelette Sq; public long Tris { get { return (long)n / 3 * Math.Max(1, ni); } }
    public Mesh(Mb b) {
        Sq = b.Sq; n = b.I.Count; Som[] s = b.S.ToArray(); int[] ix = b.I.ToArray(); Min = new V3(9e9f, 9e9f, 9e9f); Max = Min * -1; foreach (Som v in s) { Min = new V3(Math.Min(Min.X, v.P.X), Math.Min(Min.Y, v.P.Y), Math.Min(Min.Z, v.P.Z)); Max = new V3(Math.Max(Max.X, v.P.X), Math.Max(Max.Y, v.P.Y), Math.Max(Max.Z, v.P.Z)); }
        GL.glGenVertexArrays(1, out vao); GL.glBindVertexArray(vao); GL.glGenBuffers(1, out vb); GL.glBindBuffer(0x8892, vb); Envoi(0x8892, s, s.Length * 48);
        int[] nb = { 3, 3, 4, 3, 4, 4 }, of = { 0, 12, 24, 28, 40, 44 }, ou = { 0, 1, 2, 3, 6, 7 }; for (int i = 0; i < 6; i++) { bool oc = i == 2 || i > 3; GL.glEnableVertexAttribArray(ou[i]); GL.glVertexAttribPointer(ou[i], nb[i], oc ? 0x1401 : 0x1406, oc && i != 5, 48, (IntPtr)of[i]); }
        GL.glGenBuffers(1, out ib); GL.glBindBuffer(0x8893, ib); Envoi(0x8893, ix, ix.Length * 4); GL.glBindVertexArray(0);
    }
    static void Envoi(int cible, Array a, int octets) { GCHandle h = GCHandle.Alloc(a, GCHandleType.Pinned); GL.glBufferData(cible, (IntPtr)octets, h.AddrOfPinnedObject(), 0x88E4); h.Free(); }
    /// 8 flottants par instance : x y z échelle, rotation, teinte, vent, libre
    public void Instances(List<float> d0) { ni = d0.Count / 8; if (ni == 0) return; List<float> d = Ranger(d0); GL.glBindVertexArray(vao); GL.glGenBuffers(1, out inst); GL.glBindBuffer(0x8892, inst); float[] a = d.ToArray(); Envoi(0x8892, a, a.Length * 4); for (int i = 0; i < 2; i++) { GL.glEnableVertexAttribArray(4 + i); GL.glVertexAttribPointer(4 + i, 4, 0x1406, false, 32, (IntPtr)(i * 16)); GL.glVertexAttribDivisor(4 + i, 1); } GL.glBindVertexArray(0); }
    public void Dessin() { GL.glBindVertexArray(vao); if (inst != 0) { GL.glBindBuffer(0x8892, inst); int i = 0; while (i < zones.Count) { if (!Visible(zones[i])) { i++; continue; } int a = (int)zones[i][0], c = 0; while (i < zones.Count && Visible(zones[i])) { c += (int)zones[i][1]; i++; } for (int k = 0; k < 2; k++) GL.glVertexAttribPointer(4 + k, 4, 0x1406, false, 32, (IntPtr)(a * 32 + k * 16)); GL.glDrawElementsInstanced(4, n, 0x1405, IntPtr.Zero, c); } } else GL.glDrawElements(4, n, 0x1405, IntPtr.Zero); }
    // Instances rangées par zones de 12 m : seules les zones visibles sont dessinées.
    readonly List<float[]> zones = new List<float[]>(); static readonly float[][] plans = new float[6][]; public static float Loin = 999, Pres = 0; public static V3 Oeil;
    public static void Champ(float[] m) { for (int i = 0; i < 6; i++) { float s = i % 2 == 0 ? 1 : -1; int l = i / 2; float a = m[3] + s * m[l], b = m[7] + s * m[4 + l], c = m[11] + s * m[8 + l], d = m[15] + s * m[12 + l], g = (float)Math.Sqrt(a * a + b * b + c * c); if (g < 1e-6f) g = 1; plans[i] = new float[] { a / g, b / g, c / g, d / g }; } }
    static bool Visible(float[] z) { float dx = z[2] - Oeil.X, dz = z[3] - Oeil.Z; float d2 = dx * dx + dz * dz; if (d2 >= Loin * Loin || d2 < Pres * Pres) return false; foreach (float[] p in plans) if (p[0] * z[2] + p[1] * 2 + p[2] * z[3] + p[3] < -15) return false; return true; }
    List<float> Ranger(List<float> d) { zones.Clear(); SortedDictionary<int, List<int>> c = new SortedDictionary<int, List<int>>(); for (int i = 0; i < ni; i++) { int k = ((int)Math.Floor(d[i * 8 + 2] / 12) + 50) * 1000 + (int)Math.Floor(d[i * 8] / 12) + 50; List<int> l; if (!c.TryGetValue(k, out l)) c[k] = l = new List<int>(); l.Add(i); } List<float> r = new List<float>(d.Count); int n0 = 0; foreach (KeyValuePair<int, List<int>> k in c) { zones.Add(new float[] { n0, k.Value.Count, (k.Key % 1000 - 50) * 12 + 6, (k.Key / 1000 - 50) * 12 + 6 }); n0 += k.Value.Count; foreach (int i in k.Value) for (int q = 0; q < 8; q++) r.Add(d[i * 8 + q]); } return r; }
    public void Liberer() { GL.glDeleteBuffers(1, ref vb); GL.glDeleteBuffers(1, ref ib); if (inst != 0) GL.glDeleteBuffers(1, ref inst); GL.glDeleteVertexArrays(1, ref vao); }
}
