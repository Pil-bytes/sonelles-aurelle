// Ouvre WebGL 2 sur la page et adapte les quelques appels qui n'existent pas sous la même forme.
#include <GLES3/gl3.h>
#include <emscripten/html5.h>
#include <string.h>
#include <stdlib.h>
static char journal[4096];
int gx_creer(void) {
    EmscriptenWebGLContextAttributes a; emscripten_webgl_init_context_attributes(&a);
    a.alpha = 0; a.depth = 0; a.stencil = 0; a.antialias = 0; a.majorVersion = 2; a.minorVersion = 0; a.powerPreference = EM_WEBGL_POWER_PREFERENCE_HIGH_PERFORMANCE;
    EMSCRIPTEN_WEBGL_CONTEXT_HANDLE c = emscripten_webgl_create_context("#monde", &a); if (c <= 0) return 0; emscripten_webgl_make_context_current(c);
    return emscripten_webgl_enable_extension(c, "EXT_color_buffer_float") ? 2 : 1;
}
const char* gx_carte(void) { return (const char*)glGetString(GL_RENDERER); }
/// Compile un programme d'ombrage ; rend 0 et garde le message en cas d'échec.
int gx_ombrage(int genre, const char* source) {
    GLuint s = glCreateShader(genre); GLint ok = 0; glShaderSource(s, 1, &source, 0); glCompileShader(s); glGetShaderiv(s, GL_COMPILE_STATUS, &ok);
    if (!ok) { glGetShaderInfoLog(s, sizeof journal, 0, journal); return 0; } return s;
}
int gx_lier(int p) { GLint ok = 0; glLinkProgram(p); glGetProgramiv(p, GL_LINK_STATUS, &ok); if (!ok) glGetProgramInfoLog(p, sizeof journal, 0, journal); return ok; }
const char* gx_journal(void) { return journal; }
void gx_nom(int p, int i, const char* n) { glBindAttribLocation(p, i, n); }
int gx_uniforme(int p, const char* n) { return glGetUniformLocation(p, n); }
void gx_sanscouleur(void) { GLenum rien = GL_NONE; glDrawBuffers(1, &rien); glReadBuffer(GL_NONE); }
