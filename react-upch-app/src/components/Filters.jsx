import React, { useState, useEffect } from 'react';
import { Card, Row, Col, Button, Form } from 'react-bootstrap';

/**
 * Componente de filtros para búsqueda de autos
 * Incluye mejoras de accesibilidad
 */
const Filters = ({ onFilter, filters: externalFilters = {} }) => {
  const [showFilters, setShowFilters] = useState(false);
  const [isSearching, setIsSearching] = useState(false);
  const [filters, setFilters] = useState({
    marca: externalFilters.marca || '',
    modelo: externalFilters.modelo || '',
    año: externalFilters.año || '',
    tipoAuto: externalFilters.tipoAuto || '',
    color: externalFilters.color || '',
    precioMinimo: externalFilters.precioMinimo || '',
    precioMaximo: externalFilters.precioMaximo || ''
  });

  // Sincronizar filtros cuando cambian externamente
  useEffect(() => {
    if (externalFilters) {
      setFilters({
        marca: externalFilters.marca || '',
        modelo: externalFilters.modelo || '',
        año: externalFilters.año || '',
        tipoAuto: externalFilters.tipoAuto || '',
        color: externalFilters.color || '',
        precioMinimo: externalFilters.precioMinimo || '',
        precioMaximo: externalFilters.precioMaximo || ''
      });
    }
  }, [externalFilters]);

  const handleFilterChange = (field, value) => {
    setFilters(prev => ({
      ...prev,
      [field]: value === '' ? '' : value
    }));
  };

  const handleSearch = () => {
    setIsSearching(true);
    
    // Convertir valores vacíos a undefined para no enviarlos
    const cleanFilters = Object.keys(filters).reduce((acc, key) => {
      const value = filters[key];
      if (value !== '' && value !== null && value !== undefined) {
        // Convertir año y precios a números si no están vacíos
        if (key === 'año') {
          acc[key] = parseInt(value, 10);
        } else if (key === 'precioMinimo' || key === 'precioMaximo') {
          acc[key] = parseFloat(value);
        } else {
          acc[key] = value;
        }
      }
      return acc;
    }, {});
    
    onFilter(cleanFilters);
    // Resetear estado de búsqueda después de un breve delay
    setTimeout(() => setIsSearching(false), 300);
  };

  const handleReset = () => {
    const resetFilters = {
      marca: '',
      modelo: '',
      año: '',
      tipoAuto: '',
      color: '',
      precioMinimo: '',
      precioMaximo: ''
    };
    setFilters(resetFilters);
    onFilter({});
  };

  const tiposAuto = [
    { value: 'Sedan', label: 'Sedan' },
    { value: 'SUV', label: 'SUV' },
    { value: 'Hatchback', label: 'Hatchback' },
    { value: 'Coupe', label: 'Coupe' },
    { value: 'Pickup', label: 'Pickup' },
    { value: 'Van', label: 'Van' },
  ];

  // Generar años desde 1900 hasta el año actual + 1
  const currentYear = new Date().getFullYear();
  const años = Array.from({ length: currentYear + 2 - 1900 }, (_, i) => currentYear + 1 - i);

  return (
    <>
      <div className="d-flex justify-content-end align-items-center mb-3">
        <Button 
          variant="outline-primary" 
          size="sm" 
          className="px-4"
          onClick={() => setShowFilters(!showFilters)}
          aria-expanded={showFilters}
          aria-controls="filtros-content"
          aria-label={showFilters ? 'Ocultar filtros' : 'Mostrar filtros'}
        >
          <i className="bi bi-sliders" aria-hidden="true"></i> Filtros
        </Button>
      </div>
      
      {showFilters && (
        <div 
          id="filtros-content" 
          className="mb-4 filtros-content"
          role="region"
          aria-labelledby="filtros-heading"
        >
          <Card className="border-0 shadow-sm">
            <Card.Body>
              <h4 id="filtros-heading" className="visually-hidden">Filtros de búsqueda</h4>
              <Row className="py-3">
                <Col xs={12} lg={4} className="mb-3 mb-lg-0">
                  <Form.Label htmlFor="filtro-marca" className="visually-hidden">
                    Marca
                  </Form.Label>
                  <Form.Control
                    type="text"
                    id="filtro-marca"
                    placeholder="Marca"
                    value={filters.marca}
                    onChange={(e) => handleFilterChange('marca', e.target.value)}
                    aria-label="Filtrar por marca"
                  />
                </Col>
                <Col xs={12} lg={4} className="mb-3 mb-lg-0">
                  <Form.Label htmlFor="filtro-modelo" className="visually-hidden">
                    Modelo
                  </Form.Label>
                  <Form.Control
                    type="text"
                    id="filtro-modelo"
                    placeholder="Modelo"
                    value={filters.modelo}
                    onChange={(e) => handleFilterChange('modelo', e.target.value)}
                    aria-label="Filtrar por modelo"
                  />
                </Col>
                <Col xs={12} lg={4} className="mb-3 mb-lg-0">
                  <Form.Label htmlFor="filtro-año" className="visually-hidden">
                    Año
                  </Form.Label>
                  <Form.Select
                    id="filtro-año"
                    value={filters.año}
                    onChange={(e) => handleFilterChange('año', e.target.value)}
                    aria-label="Filtrar por año"
                  >
                    <option value="">Todos los años</option>
                    {años.map(año => (
                      <option key={año} value={año}>{año}</option>
                    ))}
                  </Form.Select>
                </Col>
                <Col xs={12} lg={4} className="mb-3 mb-lg-0">
                  <Form.Label htmlFor="filtro-tipoAuto" className="visually-hidden">
                    Tipo de Auto
                  </Form.Label>
                  <Form.Select
                    id="filtro-tipoAuto"
                    value={filters.tipoAuto}
                    onChange={(e) => handleFilterChange('tipoAuto', e.target.value)}
                    aria-label="Filtrar por tipo de auto"
                  >
                    <option value="">Todos los tipos</option>
                    <optgroup label="TIPO DE AUTO">
                      {tiposAuto.map(tipo => (
                        <option key={tipo.value} value={tipo.value}>{tipo.label}</option>
                      ))}
                    </optgroup>
                  </Form.Select>
                </Col>
                <Col xs={12} lg={4} className="mb-3 mb-lg-0">
                  <Form.Label htmlFor="filtro-color" className="visually-hidden">
                    Color
                  </Form.Label>
                  <Form.Control
                    type="text"
                    id="filtro-color"
                    placeholder="Color"
                    value={filters.color}
                    onChange={(e) => handleFilterChange('color', e.target.value)}
                    aria-label="Filtrar por color"
                  />
                </Col>
                <Col xs={12} lg={6} className="mb-3 mb-lg-0">
                  <Form.Label htmlFor="filtro-precioMinimo" className="visually-hidden">
                    Precio Mínimo
                  </Form.Label>
                  <Form.Control
                    type="number"
                    id="filtro-precioMinimo"
                    placeholder="Precio mínimo"
                    min="0"
                    step="0.01"
                    value={filters.precioMinimo}
                    onChange={(e) => handleFilterChange('precioMinimo', e.target.value)}
                    aria-label="Filtrar por precio mínimo"
                  />
                </Col>
                <Col xs={12} lg={6} className="mb-3 mb-lg-0">
                  <Form.Label htmlFor="filtro-precioMaximo" className="visually-hidden">
                    Precio Máximo
                  </Form.Label>
                  <Form.Control
                    type="number"
                    id="filtro-precioMaximo"
                    placeholder="Precio máximo"
                    min="0"
                    step="0.01"
                    value={filters.precioMaximo}
                    onChange={(e) => handleFilterChange('precioMaximo', e.target.value)}
                    aria-label="Filtrar por precio máximo"
                  />
                </Col>
                <Col xs={12} className="d-flex gap-2 mt-2">
                  <Button 
                    variant="primary" 
                    size="sm" 
                    className="px-4 btn-search flex-grow-1"
                    onClick={handleSearch}
                    disabled={isSearching}
                    aria-label="Aplicar filtros de búsqueda"
                  >
                    <i className={`bi ${isSearching ? 'bi-hourglass-split' : 'bi-search'} me-2`} aria-hidden="true"></i> 
                    {isSearching ? 'Buscando...' : 'Buscar'}
                  </Button>
                  <Button 
                    variant="outline-secondary" 
                    size="sm" 
                    className="px-3"
                    onClick={handleReset}
                    aria-label="Limpiar filtros"
                  >
                    <i className="bi bi-x-lg" aria-hidden="true"></i>
                  </Button>
                </Col>
              </Row>
            </Card.Body>
          </Card>
        </div>
      )}
    </>
  );
};

export default Filters;