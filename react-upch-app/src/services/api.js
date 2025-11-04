import axios from 'axios';

/**
 * Servicio API para gestión de autos
 * Maneja todas las llamadas HTTP a la API backend usando axios
 */

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000/api';

// Crear instancia de axios con configuración base
const apiClient = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
});

/**
 * Interceptor para manejar respuestas del backend
 * El backend siempre retorna: { message: null, data: T }
 * Donde T es el tipo de datos (PaginationResultDto, GetAutoByIdResponse, string, etc.)
 * Si es exitosa, el status code está en el rango 200-299
 */
apiClient.interceptors.response.use(
  (response) => {
    // Si el status code está en el rango 200-299, la respuesta es exitosa
    // El backend siempre retorna { message: null, data: T }
    // Retornamos directamente response.data.data
    return response.data.data;
  },
  (error) => {
    // Si la petición fue cancelada, rechazar con AbortError
    if (error.code === 'ERR_CANCELED' || error.name === 'AbortError' || error.name === 'CanceledError') {
      const abortError = new Error('Request canceled');
      abortError.name = 'AbortError';
      return Promise.reject(abortError);
    }

    // Manejo de errores
    if (error.response) {
      // El servidor respondió con un código de estado fuera del rango 2xx
      const status = error.response.status;
      const errorData = error.response.data;
      
      // El backend retorna errores en formato { message: string, data: {...} }
      const errorMessage = errorData?.message || errorData?.data?.message || `Error ${status}: ${error.response.statusText}`;
      return Promise.reject(new Error(errorMessage));
    } else if (error.request) {
      // La petición fue hecha pero no se recibió respuesta
      return Promise.reject(new Error('No se pudo conectar con el servidor. Por favor, verifica tu conexión.'));
    } else {
      // Algo pasó al configurar la petición
      return Promise.reject(new Error(error.message || 'Error desconocido'));
    }
  }
);

/**
 * Construir query params desde un objeto de parámetros
 * Convierte nombres de propiedades a PascalCase según convención .NET
 */
const buildQueryParams = (params) => {
  const queryParams = {};
  
  // Mapeo de nombres de propiedades del frontend a los del backend
  const paramMapping = {
    pageNumber: 'PageNumber',
    pageSize: 'PageSize',
    sortField: 'SortField',
    sortType: 'SortType',
    marca: 'Marca',
    modelo: 'Modelo',
    año: 'Año',
    tipoAuto: 'TipoAuto',
    color: 'Color',
    precioMinimo: 'PrecioMinimo',
    precioMaximo: 'PrecioMaximo'
  };
  
  Object.keys(params).forEach(key => {
    const value = params[key];
    if (value !== null && value !== undefined && value !== '') {
      const backendKey = paramMapping[key] || key;
      queryParams[backendKey] = value;
    }
  });
  
  return queryParams;
};

/**
 * Servicio de autos
 */
export const autoService = {
  /**
   * Obtener lista de autos con paginación y filtros opcionales
   * @param {Object} params - Parámetros de paginación y filtros
   * @param {AbortSignal} signal - Signal para cancelar la petición
   * @returns {Promise<Object>} { count: number, entities: Array }
   */
  getAutos: async (params = {}, signal = null) => {
    const queryParams = buildQueryParams(params);
    const config = { params: queryParams };
    if (signal) {
      config.signal = signal;
    }
    return apiClient.get('/Auto', config);
  },

  /**
   * Obtener un auto por ID
   * @param {number|string} id - ID del auto
   * @returns {Promise<Object>} Auto
   */
  getAutoById: async (id) => {
    return apiClient.get(`/Auto/${id}`);
  },

  /**
   * Crear un nuevo auto
   * @param {Object} autoData - Datos del auto
   * @returns {Promise<string>} Mensaje de éxito
   */
  createAuto: async (autoData) => {
    return apiClient.post('/Auto', autoData);
  },

  /**
   * Actualizar un auto existente
   * @param {Object} autoData - Datos actualizados del auto (debe incluir Id)
   * @returns {Promise<string>} Mensaje de éxito
   */
  updateAuto: async (autoData) => {
    return apiClient.put('/Auto', autoData);
  },

  /**
   * Eliminar un auto
   * @param {number|string} id - ID del auto
   * @returns {Promise<string>} Mensaje de éxito
   */
  deleteAuto: async (id) => {
    return apiClient.delete(`/Auto/${id}`);
  },
};