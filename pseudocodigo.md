INICIO
    ESCRIBIR "--- Puerta 1 ---"
    LEER palabra
    SI palabra = "abracadabra" ENTONCES
        ESCRIBIR "La Puerta 1 se abre"
    SINO
        ESCRIBIR "La Puerta 1 permanece cerrada"
    FIN SI

    ESCRIBIR "--- Puerta 2 ---"
    LEER edad
    SI edad >= 18 Y edad <= 40 ENTONCES
        ESCRIBIR "La Puerta 2 se abre"
    SINO
        ESCRIBIR "La Puerta 2 no se abre"
    FIN SI

    ESCRIBIR "--- Puerta 3 ---"
    LEER numero
    SI numero MOD 2 = 0 Y numero MOD 5 = 0 ENTONCES
        ESCRIBIR "La Puerta 3 se abre"
    SINO
        ESCRIBIR "La Puerta 3 sigue cerrada"
    FIN SI
FIN