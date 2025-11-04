import React from 'react';
import { Navbar as BootstrapNavbar, Container } from 'react-bootstrap';

/**
 * Componente de barra de navegación
 * Incluye mejoras de accesibilidad
 */
const Navbar = () => {
  return (
    <BootstrapNavbar 
      expand="lg" 
      bg="dark" 
      variant="dark"
      role="banner"
      aria-label="Navegación principal"
    >
      <Container fluid>
        <BootstrapNavbar.Brand className="mx-auto">
          <img 
            src="https://logo.clearbit.com/clearbit.com" 
            alt="Logo de la empresa"
            className="d-inline-block align-text-top" 
            height="30"
            aria-hidden="true"
          />
          <span className="visually-hidden">UPCH - Sistema de gestión de autos</span>
        </BootstrapNavbar.Brand>
      </Container>
    </BootstrapNavbar>
  );
};

export default Navbar;