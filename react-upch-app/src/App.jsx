import React, { useState } from 'react';
import { Col, Container, Row } from 'react-bootstrap';
import './App.css';
import Filters from './components/Filters';
import Navbar from './components/Navbar';
import AutosTable from './components/AutosTable';
import { AutosProvider } from './context/AutosContext';
import { useAutosContext } from './hooks/useAutosContext';

/**
 * Componente principal de la aplicación
 * Maneja el estado de filtros y provee el contexto de autos
 */
function AppContent() {
  const { applyFilters } = useAutosContext();
  const [filters, setFilters] = useState({
    marca: '',
    modelo: '',
    año: '',
    tipoAuto: '',
    color: '',
    precioMinimo: '',
    precioMaximo: ''
  });

  const handleFilter = (newFilters) => {
    setFilters(newFilters);
    // Aplicar filtros y recargar lista
    applyFilters(newFilters);
  };

  return (
    <>
      <Navbar />
      <main role="main">
        <Container className="pt-3">
          <Row>
            <Col xs={12} md={6}>
              <div className="dt-title">
                <h1 className="h3">Listado de autos</h1>
              </div>
            </Col>
            <Col xs={12} md={6} className="mt-3">
              <Filters onFilter={handleFilter} filters={filters} />
            </Col>
            <Col xs={12} className="pt-4">
              <AutosTable />
            </Col>
          </Row>
        </Container>
      </main>
    </>
  );
}

/**
 * Componente raíz con Providers
 */
function App() {
  return (
    <AutosProvider>
      <AppContent />
    </AutosProvider>
  );
}

export default App;