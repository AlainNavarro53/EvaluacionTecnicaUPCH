import { useCallback, useEffect, useRef, useState } from 'react';
import { autoService } from '../services/api';

/**
 * Hook personalizado para gestión de autos
 * Implementación simple y directa
 */
export const useAutos = () => {
  const [autos, setAutos] = useState([]);
  const [totalCount, setTotalCount] = useState(0);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);
  const [filters, setFilters] = useState({});
  const [pagination, setPagination] = useState({
    pageNumber: 0,
    pageSize: 10,
    sortField: null,
    sortType: 0,
  });

  // Ref para cancelar peticiones anteriores cuando cambian los parámetros
  const abortControllerRef = useRef(null);

  /**
   * Función para cargar autos desde la API
   */
  const loadAutos = useCallback(async () => {
    // Cancelar petición anterior si existe (cuando cambian filtros/paginación)
    if (abortControllerRef.current) {
      abortControllerRef.current.abort();
    }

    // Crear nuevo AbortController para esta petición
    const abortController = new AbortController();
    abortControllerRef.current = abortController;

    setLoading(true);
    setError(null);

    try {
      if (!import.meta.env.VITE_API_BASE_URL) {
        throw new Error('VITE_API_BASE_URL no está configurada.');
      }

      // Preparar parámetros
      const params = {
        PageNumber: pagination.pageNumber,
        PageSize: pagination.pageSize,
        SortType: pagination.sortType,
        ...(pagination.sortField && { SortField: pagination.sortField }),
        ...(filters.marca && { Marca: filters.marca }),
        ...(filters.modelo && { Modelo: filters.modelo }),
        ...(filters.año && { Año: parseInt(filters.año, 10) }),
        ...(filters.tipoAuto && { TipoAuto: filters.tipoAuto }),
        ...(filters.color && { Color: filters.color }),
        ...(filters.precioMinimo && filters.precioMinimo !== '' && { PrecioMinimo: parseFloat(filters.precioMinimo) }),
        ...(filters.precioMaximo && filters.precioMaximo !== '' && { PrecioMaximo: parseFloat(filters.precioMaximo) }),
      };

      const data = await autoService.getAutos(params, abortController.signal);
      
      // Solo actualizar si la petición no fue cancelada
      if (!abortController.signal.aborted) {
        setAutos(data.entities || []);
        setTotalCount(data.count || 0);
      }
    } catch (err) {
      // Ignorar errores de cancelación silenciosamente
      if (err.name === 'AbortError' || err.name === 'CanceledError') {
        return;
      }
      // Solo actualizar error si la petición no fue cancelada
      if (!abortController.signal.aborted) {
        setError(err.message);
        console.error('Error loading autos:', err);
      }
    } finally {
      // Solo actualizar el estado de loading si la petición no fue cancelada
      if (!abortController.signal.aborted) {
        setLoading(false);
      }
    }
  }, [filters, pagination]);

  /**
   * Aplicar filtros (desde botón buscar)
   */
  const applyFilters = useCallback((newFilters) => {
    setFilters(newFilters);
    setPagination(prev => ({ ...prev, pageNumber: 0 }));
  }, []);

  /**
   * Cambiar paginación
   */
  const changePagination = useCallback((newPagination) => {
    setPagination(newPagination);
  }, []);

  /**
   * Cambiar ordenamiento (sort)
   */
  const changeSort = useCallback((sortField, sortType) => {
    setPagination(prev => ({
      ...prev,
      sortField,
      sortType,
      pageNumber: 0,
    }));
  }, []);

  /**
   * Crear auto
   */
  const createAuto = useCallback(async (autoData) => {
    setLoading(true);
    setError(null);
    try {
      await autoService.createAuto(autoData);
      await loadAutos(); // Recargar lista
      return { success: true };
    } catch (err) {
      setError(err.message);
      throw err;
    } finally {
      setLoading(false);
    }
  }, [loadAutos]);

  /**
   * Actualizar auto
   */
  const updateAuto = useCallback(async (autoData) => {
    setLoading(true);
    setError(null);
    try {
      await autoService.updateAuto(autoData);
      await loadAutos(); // Recargar lista
      return { success: true };
    } catch (err) {
      setError(err.message);
      throw err;
    } finally {
      setLoading(false);
    }
  }, [loadAutos]);

  /**
   * Eliminar auto
   */
  const deleteAuto = useCallback(async (id) => {
    setLoading(true);
    setError(null);
    try {
      await autoService.deleteAuto(id);
      await loadAutos(); // Recargar lista
    } catch (err) {
      setError(err.message);
      throw err;
    } finally {
      setLoading(false);
    }
  }, [loadAutos]);

  /**
   * Eliminar múltiples autos
   */
  const deleteAutos = useCallback(async (ids) => {
    setLoading(true);
    setError(null);
    try {
      await Promise.all(ids.map(id => autoService.deleteAuto(id)));
      await loadAutos(); // Recargar lista
    } catch (err) {
      setError(err.message);
      throw err;
    } finally {
      setLoading(false);
    }
  }, [loadAutos]);

  // Cargar datos cuando cambian filters o pagination
  useEffect(() => {
    loadAutos();

    // Cleanup: cancelar petición pendiente al desmontar
    return () => {
      if (abortControllerRef.current) {
        abortControllerRef.current.abort();
        abortControllerRef.current = null;
      }
    };
  }, [loadAutos]);

  return {
    autos,
    totalCount,
    loading,
    error,
    filters,
    pagination,
    applyFilters,
    changePagination,
    changeSort,
    createAuto,
    updateAuto,
    deleteAuto,
    deleteAutos,
  };
};