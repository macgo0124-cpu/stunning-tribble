cmake_minimum_required(VERSION 3.16)
project(LicenseSystem VERSION 1.0.0 LANGUAGES CXX)

# Configuración para Xbox Series S
set(CMAKE_CXX_STANDARD 17)
set(CMAKE_CXX_STANDARD_REQUIRED ON)

# Detectar plataforma Xbox
if(DEFINED XBOX_SERIES_S)
    message(STATUS "Compilando para Xbox Series S")
    set(XBOX_PLATFORM TRUE)
else()
    set(XBOX_PLATFORM FALSE)
endif()

# Archivos fuente
set(SOURCES
    main.cpp
    License.cpp
)

# Headers
set(HEADERS
    License.h
)

# Crear ejecutable
add_executable(license_app ${SOURCES} ${HEADERS})

# Librerías requeridas
find_package(nlohmann_json 3.2.0 QUIET)
if(nlohmann_json_FOUND)
    target_link_libraries(license_app PRIVATE nlohmann_json::nlohmann_json)
else()
    message(WARNING "nlohmann_json no encontrado. Usando versión header-only.")
    target_include_directories(license_app PRIVATE ${CMAKE_CURRENT_SOURCE_DIR}/include)
endif()

# Opciones de compilación Xbox Series S
if(XBOX_PLATFORM)
    target_compile_options(license_app PRIVATE
        /W4
        /WX
        /O2
        /arch:AVX2
    )
    message(STATUS "Opciones de Xbox Series S aplicadas")
else()
    # Opciones generales C++
    if(MSVC)
        target_compile_options(license_app PRIVATE /W4 /O2)
    else()
        target_compile_options(license_app PRIVATE -Wall -Wextra -O2)
    endif()
endif()

# Información de compilación
message(STATUS "=== License System Configuration ===")
message(STATUS "Proyecto: ${PROJECT_NAME}")
message(STATUS "Versión: ${PROJECT_VERSION}")
message(STATUS "C++ Standard: ${CMAKE_CXX_STANDARD}")
message(STATUS "Xbox Series S: ${XBOX_PLATFORM}")
message(STATUS "=====================================")
