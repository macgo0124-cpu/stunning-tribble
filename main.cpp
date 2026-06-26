#include "License.h"

int main() {
    // Crear instancia de licencia
    License license;
    
    // Cargar datos desde JSON
    license.loadFromJSON("license.json");
    
    // Mostrar información
    license.displayInfo();
    
    return 0;
}
