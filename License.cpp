#include "License.h"
#include <fstream>
#include <sstream>
#include <algorithm>
#include <nlohmann/json.hpp>

using json = nlohmann::json;

// Constructor
License::License() 
    : licenseKey(""), owner(""), product(""), type(""), 
      status(""), purchaseDate(""), expirationDate("") {}

// Load from JSON file
void License::loadFromJSON(const std::string& filename) {
    try {
        std::ifstream file(filename);
        if (!file.is_open()) {
            throw std::runtime_error("Could not open file: " + filename);
        }
        
        json data;
        file >> data;
        
        licenseKey = data["licenseKey"];
        owner = data["owner"];
        product = data["product"];
        type = data["type"];
        status = data["status"];
        purchaseDate = data["purchaseDate"];
        expirationDate = data["expirationDate"];
        
        file.close();
    } catch (const std::exception& e) {
        std::cerr << "Error loading JSON: " << e.what() << std::endl;
    }
}

// Validate license
bool License::isValid() const {
    if (status != "Active") {
        return false;
    }
    
    // Parse expiration date (YYYY-MM-DD format)
    std::tm expTime = {};
    std::istringstream expStream(expirationDate);
    expStream >> std::get_time(&expTime, "%Y-%m-%d");
    
    // Get current time
    auto now = std::chrono::system_clock::now();
    auto expTimePoint = std::chrono::system_clock::from_time_t(std::mktime(&expTime));
    
    return now < expTimePoint;
}

// Calculate remaining days
int License::daysRemaining() const {
    if (!isValid()) {
        return 0;
    }
    
    // Parse expiration date
    std::tm expTime = {};
    std::istringstream expStream(expirationDate);
    expStream >> std::get_time(&expTime, "%Y-%m-%d");
    
    auto expTimePoint = std::chrono::system_clock::from_time_t(std::mktime(&expTime));
    auto now = std::chrono::system_clock::now();
    
    auto duration = std::chrono::duration_cast<std::chrono::hours>(expTimePoint - now);
    return static_cast<int>(duration.count() / 24);
}

// Display license information
void License::displayInfo() const {
    std::cout << "=== INFORMACIÓN DE LICENCIA ===" << std::endl;
    std::cout << "Clave: " << licenseKey << std::endl;
    std::cout << "Propietario: " << owner << std::endl;
    std::cout << "Producto: " << product << std::endl;
    std::cout << "Tipo: " << type << std::endl;
    std::cout << "Estado: " << status << std::endl;
    std::cout << "Compra: " << purchaseDate << std::endl;
    std::cout << "Vencimiento: " << expirationDate << std::endl;
    std::cout << std::endl;
    
    if (isValid()) {
        std::cout << "✅ Licencia válida" << std::endl;
        std::cout << "Días restantes: " << daysRemaining() << std::endl;
    } else {
        std::cout << "❌ Licencia expirada o inactiva" << std::endl;
    }
}
