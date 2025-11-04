/**
 * Utilidades de validación para formularios
 */

/**
 * Valida un año
 * @param {number} year - Año a validar
 * @returns {boolean} true si es válido
 */
export const isValidYear = (year) => {
  const currentYear = new Date().getFullYear();
  return year >= 1900 && year <= currentYear + 1;
};

/**
 * Valida un VIN (Vehicle Identification Number)
 * @param {string} vin - VIN a validar
 * @returns {boolean} true si es válido
 */
export const isValidVin = (vin) => {
  if (!vin) return true; // VIN es opcional
  
  // VIN debe tener exactamente 17 caracteres alfanuméricos
  // No debe contener I, O, Q para evitar confusión
  const vinRegex = /^[A-HJ-NPR-Z0-9]{17}$/;
  return vinRegex.test(vin);
};

/**
 * Valida que un campo no esté vacío
 * @param {string} value - Valor a validar
 * @returns {boolean} true si no está vacío
 */
export const isRequired = (value) => {
  return value !== null && value !== undefined && value.toString().trim() !== '';
};

/**
 * Valida la longitud mínima de un campo
 * @param {string} value - Valor a validar
 * @param {number} minLength - Longitud mínima
 * @returns {boolean} true si cumple con la longitud
 */
export const hasMinLength = (value, minLength) => {
  return value && value.toString().length >= minLength;
};

/**
 * Valida los datos de un auto
 * @param {Object} autoData - Datos del auto
 * @returns {Object} { isValid: boolean, errors: Object }
 */
export const validateAuto = (autoData) => {
  const errors = {};

  if (!isRequired(autoData.marca)) {
    errors.marca = 'La marca es requerida';
  } else if (!hasMinLength(autoData.marca, 2)) {
    errors.marca = 'La marca debe tener al menos 2 caracteres';
  } else if (autoData.marca.length > 100) {
    errors.marca = 'La marca no puede exceder 100 caracteres';
  }

  if (!isRequired(autoData.modelo)) {
    errors.modelo = 'El modelo es requerido';
  } else if (!hasMinLength(autoData.modelo, 2)) {
    errors.modelo = 'El modelo debe tener al menos 2 caracteres';
  } else if (autoData.modelo.length > 100) {
    errors.modelo = 'El modelo no puede exceder 100 caracteres';
  }

  if (autoData.año === undefined || autoData.año === null) {
    errors.año = 'El año es requerido';
  } else if (!isValidYear(autoData.año)) {
    errors.año = `El año debe estar entre 1900 y ${new Date().getFullYear() + 1}`;
  }

  if (autoData.tipoAuto && autoData.tipoAuto.length > 50) {
    errors.tipoAuto = 'El tipo de auto no puede exceder 50 caracteres';
  }

  if (autoData.cantidadAsientos !== undefined && autoData.cantidadAsientos !== null) {
    if (autoData.cantidadAsientos < 1 || autoData.cantidadAsientos > 50) {
      errors.cantidadAsientos = 'La cantidad de asientos debe estar entre 1 y 50';
    }
  }

  if (autoData.color && autoData.color.length > 50) {
    errors.color = 'El color no puede exceder 50 caracteres';
  }

  if (autoData.vin) {
    if (autoData.vin.length > 50) {
      errors.vin = 'El VIN no puede exceder 50 caracteres';
    } else if (!isValidVin(autoData.vin)) {
      errors.vin = 'El VIN debe tener 17 caracteres alfanuméricos válidos (sin I, O, Q)';
    }
  }

  if (autoData.precio !== undefined && autoData.precio !== null) {
    if (autoData.precio <= 0) {
      errors.precio = 'El precio debe ser mayor a 0';
    } else if (autoData.precio > 10000000) {
      errors.precio = 'El precio no puede exceder 10,000,000';
    }
  }

  return {
    isValid: Object.keys(errors).length === 0,
    errors,
  };
};