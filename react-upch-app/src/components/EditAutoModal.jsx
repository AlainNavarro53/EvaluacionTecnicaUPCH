import React, { useEffect, useState } from 'react';
import { Button, Col, Form, Modal, Row } from 'react-bootstrap';
import Swal from 'sweetalert2';
import { validateAuto } from '../utils/validations';

/**
 * Modal para editar auto
 * Incluye validaciones y mejoras de accesibilidad
 */
const EditAutoModal = ({ show, onHide, auto, onSave }) => {
  const [formData, setFormData] = useState({
    marca: '',
    modelo: '',
    año: '',
    tipoAuto: '',
    cantidadAsientos: '',
    color: '',
    vin: '',
    precio: ''
  });

  const [errors, setErrors] = useState({});
  const [isSubmitting, setIsSubmitting] = useState(false);

  useEffect(() => {
    if (auto) {
      setFormData({
        marca: auto.marca || '',
        modelo: auto.modelo || '',
        año: auto.año || '',
        tipoAuto: auto.tipoAuto || '',
        cantidadAsientos: auto.cantidadAsientos || '',
        color: auto.color || '',
        vin: auto.vin || '',
        precio: auto.precio || ''
      });
      setErrors({});
    }
  }, [auto]);

  // Limpiar errores cuando el modal se cierra
  useEffect(() => {
    if (!show) {
      setErrors({});
      setIsSubmitting(false);
    }
  }, [show]);

  const handleChange = (e) => {
    const { name, value } = e.target;
    setFormData(prev => ({
      ...prev,
      [name]: value
    }));
    // Limpiar error del campo cuando el usuario empieza a escribir
    if (errors[name]) {
      setErrors(prev => ({
        ...prev,
        [name]: ''
      }));
    }
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setIsSubmitting(true);

    // Preparar datos para validación (convertir strings a números donde corresponda)
    const dataToValidate = {
      ...formData,
      año: formData.año ? parseInt(formData.año, 10) : null,
      cantidadAsientos: formData.cantidadAsientos ? parseInt(formData.cantidadAsientos, 10) : null,
      precio: formData.precio ? parseFloat(formData.precio) : null,
    };

    // Validar datos
    const validation = validateAuto(dataToValidate);
    
    if (!validation.isValid) {
      setErrors(validation.errors);
      setIsSubmitting(false);
      return;
    }

    try {
      // Confirmar antes de guardar
      const result = await Swal.fire({
        title: '¿Estás seguro de guardar los cambios?',
        icon: 'question',
        showCancelButton: true,
        confirmButtonText: 'Sí, guardar',
        cancelButtonText: 'No, cancelar',
        confirmButtonColor: '#0d6efd',
        cancelButtonColor: '#6c757d',
      });

      if (result.isConfirmed) {
        // Preparar datos para enviar al backend
        const autoData = {
          id: auto.id,
          marca: formData.marca.trim(),
          modelo: formData.modelo.trim(),
          año: dataToValidate.año,
          tipoAuto: formData.tipoAuto.trim() || null,
          cantidadAsientos: dataToValidate.cantidadAsientos || null,
          color: formData.color.trim() || null,
          vin: formData.vin.trim() || null,
          precio: dataToValidate.precio || null,
        };

        await onSave(autoData);
        Swal.fire({
          title: 'Guardado',
          text: 'Los cambios han sido guardados correctamente.',
          icon: 'success',
          confirmButtonColor: '#0d6efd',
        });
        onHide();
      }
    } catch (error) {
      Swal.fire({
        title: 'Error',
        text: error.message || 'Ocurrió un error al guardar los cambios.',
        icon: 'error',
        confirmButtonColor: '#dc3545',
      });
    } finally {
      setIsSubmitting(false);
    }
  };

  // Generar años desde 1900 hasta el año actual + 1
  const currentYear = new Date().getFullYear();
  const años = Array.from({ length: currentYear + 2 - 1900 }, (_, i) => currentYear + 1 - i);

  const tiposAuto = [
    { value: 'Sedan', label: 'Sedan' },
    { value: 'SUV', label: 'SUV' },
    { value: 'Hatchback', label: 'Hatchback' },
    { value: 'Coupe', label: 'Coupe' },
    { value: 'Pickup', label: 'Pickup' },
    { value: 'Van', label: 'Van' },
  ];

  return (
    <Modal 
      show={show} 
      onHide={onHide} 
      centered
      size="lg"
      aria-labelledby="edit-auto-modal-title"
      aria-describedby="edit-auto-modal-description"
    >
      <Modal.Header closeButton>
        <Modal.Title id="edit-auto-modal-title">Editar Auto</Modal.Title>
      </Modal.Header>
      <Modal.Body id="edit-auto-modal-description">
        <Form onSubmit={handleSubmit} noValidate>
          <Row>
            <Col xs={12} md={6} className="mb-3">
              <Form.Label htmlFor="editMarca">
                Marca <span className="text-danger" aria-label="requerido">*</span>
              </Form.Label>
              <Form.Control
                type="text"
                id="editMarca"
                name="marca"
                value={formData.marca}
                onChange={handleChange}
                isInvalid={!!errors.marca}
                required
                aria-required="true"
                aria-invalid={!!errors.marca}
                aria-describedby={errors.marca ? "marca-error" : undefined}
                maxLength={100}
              />
              <Form.Control.Feedback type="invalid" id="marca-error">
                {errors.marca}
              </Form.Control.Feedback>
            </Col>
            
            <Col xs={12} md={6} className="mb-3">
              <Form.Label htmlFor="editModelo">
                Modelo <span className="text-danger" aria-label="requerido">*</span>
              </Form.Label>
              <Form.Control
                type="text"
                id="editModelo"
                name="modelo"
                value={formData.modelo}
                onChange={handleChange}
                isInvalid={!!errors.modelo}
                required
                aria-required="true"
                aria-invalid={!!errors.modelo}
                aria-describedby={errors.modelo ? "modelo-error" : undefined}
                maxLength={100}
              />
              <Form.Control.Feedback type="invalid" id="modelo-error">
                {errors.modelo}
              </Form.Control.Feedback>
            </Col>
            
            <Col xs={12} md={6} className="mb-3">
              <Form.Label htmlFor="editAño">
                Año <span className="text-danger" aria-label="requerido">*</span>
              </Form.Label>
              <Form.Select
                id="editAño"
                name="año"
                value={formData.año}
                onChange={handleChange}
                isInvalid={!!errors.año}
                required
                aria-required="true"
                aria-invalid={!!errors.año}
                aria-describedby={errors.año ? "año-error" : undefined}
              >
                <option value="">Seleccione un año</option>
                {años.map(año => (
                  <option key={año} value={año}>{año}</option>
                ))}
              </Form.Select>
              <Form.Control.Feedback type="invalid" id="año-error">
                {errors.año}
              </Form.Control.Feedback>
            </Col>

            <Col xs={12} md={6} className="mb-3">
              <Form.Label htmlFor="editTipoAuto">
                Tipo de Auto
              </Form.Label>
              <Form.Select
                id="editTipoAuto"
                name="tipoAuto"
                value={formData.tipoAuto}
                onChange={handleChange}
                isInvalid={!!errors.tipoAuto}
                aria-invalid={!!errors.tipoAuto}
                aria-describedby={errors.tipoAuto ? "tipoAuto-error" : undefined}
              >
                <option value="">Seleccione un tipo</option>
                {tiposAuto.map(tipo => (
                  <option key={tipo.value} value={tipo.value}>{tipo.label}</option>
                ))}
              </Form.Select>
              <Form.Control.Feedback type="invalid" id="tipoAuto-error">
                {errors.tipoAuto}
              </Form.Control.Feedback>
            </Col>

            <Col xs={12} md={6} className="mb-3">
              <Form.Label htmlFor="editCantidadAsientos">
                Cantidad de Asientos
              </Form.Label>
              <Form.Control
                type="number"
                id="editCantidadAsientos"
                name="cantidadAsientos"
                value={formData.cantidadAsientos}
                onChange={handleChange}
                isInvalid={!!errors.cantidadAsientos}
                aria-invalid={!!errors.cantidadAsientos}
                aria-describedby={errors.cantidadAsientos ? "cantidadAsientos-error" : undefined}
                min="1"
                max="50"
              />
              <Form.Control.Feedback type="invalid" id="cantidadAsientos-error">
                {errors.cantidadAsientos}
              </Form.Control.Feedback>
            </Col>

            <Col xs={12} md={6} className="mb-3">
              <Form.Label htmlFor="editColor">
                Color
              </Form.Label>
              <Form.Control
                type="text"
                id="editColor"
                name="color"
                value={formData.color}
                onChange={handleChange}
                isInvalid={!!errors.color}
                aria-invalid={!!errors.color}
                aria-describedby={errors.color ? "color-error" : undefined}
                maxLength={50}
              />
              <Form.Control.Feedback type="invalid" id="color-error">
                {errors.color}
              </Form.Control.Feedback>
            </Col>

            <Col xs={12} md={6} className="mb-3">
              <Form.Label htmlFor="editVin">
                VIN (Vehicle Identification Number)
              </Form.Label>
              <Form.Control
                type="text"
                id="editVin"
                name="vin"
                value={formData.vin}
                onChange={handleChange}
                isInvalid={!!errors.vin}
                aria-invalid={!!errors.vin}
                aria-describedby={errors.vin ? "vin-error" : undefined}
                maxLength={17}
                style={{ fontFamily: 'monospace', textTransform: 'uppercase' }}
                placeholder="17 caracteres alfanuméricos"
              />
              <Form.Text className="text-muted">
                Debe tener exactamente 17 caracteres (sin I, O, Q)
              </Form.Text>
              <Form.Control.Feedback type="invalid" id="vin-error">
                {errors.vin}
              </Form.Control.Feedback>
            </Col>

            <Col xs={12} md={6} className="mb-3">
              <Form.Label htmlFor="editPrecio">
                Precio
              </Form.Label>
              <Form.Control
                type="number"
                id="editPrecio"
                name="precio"
                value={formData.precio}
                onChange={handleChange}
                isInvalid={!!errors.precio}
                aria-invalid={!!errors.precio}
                aria-describedby={errors.precio ? "precio-error" : undefined}
                min="0"
                step="0.01"
                placeholder="0.00"
              />
              <Form.Control.Feedback type="invalid" id="precio-error">
                {errors.precio}
              </Form.Control.Feedback>
            </Col>
          </Row>
          
          <div className="d-flex gap-2 justify-content-end mt-4">
            <Button 
              type="button" 
              variant="secondary" 
              onClick={onHide}
              disabled={isSubmitting}
              aria-label="Cancelar edición"
            >
              Cancelar
            </Button>
            <Button 
              type="submit" 
              variant="primary"
              disabled={isSubmitting}
              aria-label="Guardar cambios"
            >
              {isSubmitting ? 'Guardando...' : 'Guardar cambios'}
            </Button>
          </div>
        </Form>
      </Modal.Body>
    </Modal>
  );
};

export default EditAutoModal;
