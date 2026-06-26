#ifndef LICENSE_H
#define LICENSE_H

#include <string>
#include <iostream>
#include <chrono>
#include <ctime>

class License {
private:
    std::string licenseKey;
    std::string owner;
    std::string product;
    std::string type;
    std::string status;
    std::string purchaseDate;
    std::string expirationDate;

public:
    License();
    
    // Getters
    std::string getLicenseKey() const { return licenseKey; }
    std::string getOwner() const { return owner; }
    std::string getProduct() const { return product; }
    std::string getType() const { return type; }
    std::string getStatus() const { return status; }
    std::string getPurchaseDate() const { return purchaseDate; }
    std::string getExpirationDate() const { return expirationDate; }
    
    // Setters
    void setLicenseKey(const std::string& key) { licenseKey = key; }
    void setOwner(const std::string& o) { owner = o; }
    void setProduct(const std::string& p) { product = p; }
    void setType(const std::string& t) { type = t; }
    void setStatus(const std::string& s) { status = s; }
    void setPurchaseDate(const std::string& d) { purchaseDate = d; }
    void setExpirationDate(const std::string& d) { expirationDate = d; }
    
    // Methods
    bool isValid() const;
    int daysRemaining() const;
    void displayInfo() const;
    void loadFromJSON(const std::string& filename);
};

#endif // LICENSE_H
