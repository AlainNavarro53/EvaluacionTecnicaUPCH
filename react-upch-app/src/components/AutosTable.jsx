import React, { useState, useMemo } from 'react';
import { Card, Button, Spinner, Alert } from 'react-bootstrap';
import DataTable from 'react-data-table-component';
import EditAutoModal from './EditAutoModal';
import AddAutoModal from './AddAutoModal';
import Swal from 'sweetalert2';
import { useAutosContext } from '../hooks/useAutosContext';

/**
 * Componente de tabla de autos
 * Incluye selección múltiple, edición y eliminación
 * Mejoras de accesibilidad y manejo de estado
 * Paginación del servidor (backend)
 */
const AutosTable = () => {
  const {
    autos,
    totalCount,
    loading,
    error,
    pagination,
    changePagination,
    changeSort,
    createAuto,
    updateAuto,
    deleteAutos: deleteAutosContext,
  } = useAutosContext();

  const [selectedRows, setSelectedRows] = useState([]);
  const [toggleCleared, setToggleCleared] = useState(false);
  const [showEditModal, setShowEditModal] = useState(false);
  const [showAddModal, setShowAddModal] = useState(false);
  const [autoToEdit, setAutoToEdit] = useState(null);

  const handleSelectionChange = (state) => {
    setSelectedRows(state.selectedRows);
  };

  const handleEdit = () => {
    if (selectedRows.length === 0) {
      Swal.fire({
        icon: 'warning',
        title: 'Atención',
        text: 'Por favor, selecciona un auto para editar.',
        confirmButtonColor: '#0d6efd',
      });
      return;
    }

    if (selectedRows.length > 1) {
      Swal.fire({
        icon: 'warning',
        title: 'Atención',
        text: 'Por favor, selecciona solo un auto para editar.',
        confirmButtonColor: '#0d6efd',
      });
      return;
    }

    setAutoToEdit(selectedRows[0]);
    setShowEditModal(true);
  };

  const handleAdd = () => {
    setShowAddModal(true);
  };

  const handleDelete = async () => {
    if (selectedRows.length === 0) {
      Swal.fire({
        icon: 'warning',
        title: 'Atención',
        text: 'Por favor, selecciona al menos un auto para eliminar.',
        confirmButtonColor: '#0d6efd',
      });
      return;
    }

    const result = await Swal.fire({
      title: '¿Estás seguro?',
      text: `Se eliminarán ${selectedRows.length} auto(s). Esta acción no se puede deshacer.`,
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Sí, eliminar',
      cancelButtonText: 'Cancelar',
      confirmButtonColor: '#dc3545',
      cancelButtonColor: '#6c757d',
    });

    if (result.isConfirmed) {
      try {
        const idsToDelete = selectedRows.map(row => row.id);
        await deleteAutosContext(idsToDelete);

        setSelectedRows([]);
        setToggleCleared(!toggleCleared);

        Swal.fire({
          title: 'Eliminado',
          text: `Se eliminaron ${idsToDelete.length} auto(s) correctamente.`,
          icon: 'success',
          confirmButtonColor: '#0d6efd',
        });
      } catch (error) {
        Swal.fire({
          title: 'Error',
          text: error.message || 'Ocurrió un error al eliminar los autos.',
          icon: 'error',
          confirmButtonColor: '#dc3545',
        });
      }
    }
  };

  const handleSaveEdit = async (updatedAuto) => {
    await updateAuto(updatedAuto);
    setShowEditModal(false);
    setAutoToEdit(null);
    setSelectedRows([]);
    setToggleCleared(!toggleCleared);
  };

  const handleSaveAdd = async (autoData) => {
    await createAuto(autoData);
    setShowAddModal(false);
    setSelectedRows([]);
    setToggleCleared(!toggleCleared);
  };

  const handlePageChange = (page) => {
    const newPagination = {
      ...pagination,
      pageNumber: page - 1, // react-data-table usa base 1, backend usa base 0
    };
    changePagination(newPagination);
    setSelectedRows([]);
    setToggleCleared(!toggleCleared);
  };

  const handlePerRowsChange = (newPerPage, page) => {
    const newPagination = {
      ...pagination,
      pageSize: newPerPage,
      pageNumber: page - 1, // react-data-table usa base 1, backend usa base 0
    };
    changePagination(newPagination);
    setSelectedRows([]);
    setToggleCleared(!toggleCleared);
  };

  const handleSort = (column, sortDirection) => {
    // Convertir sortDirection de react-data-table (asc/desc) a número (0/1)
    const sortType = sortDirection === 'asc' ? 0 : 1;
    
    // Usar el id de la columna como campo de ordenamiento (ya está mapeado correctamente)
    const sortField = column.id || column.name?.toLowerCase();
    
    if (!sortField) {
      console.warn('No se pudo determinar el campo de ordenamiento:', column);
      return;
    }
    
    console.log('Sort changed:', { sortField, sortDirection, sortType });
    changeSort(sortField, sortType);
  };

  const formatCurrency = (value) => {
    if (!value) return 'N/A';
    return new Intl.NumberFormat('es-PE', {
      style: 'currency',
      currency: 'PEN',
    }).format(value);
  };

  const columns = useMemo(() => [
    {
      name: 'Marca',
      selector: row => row.marca,
      sortable: true,
      id: 'marca',
    },
    {
      name: 'Modelo',
      selector: row => row.modelo,
      sortable: true,
      id: 'modelo',
    },
    {
      name: 'Año',
      selector: row => row.año,
      sortable: true,
      width: '80px',
      id: 'año',
    },
    {
      name: 'Tipo de Auto',
      selector: row => row.tipoAuto || 'N/A',
      sortable: true,
      id: 'tipoAuto',
    },
    {
      name: 'Asientos',
      selector: row => row.cantidadAsientos || 'N/A',
      sortable: true,
      width: '100px',
      id: 'cantidadAsientos',
    },
    {
      name: 'Color',
      selector: row => row.color || 'N/A',
      sortable: true,
      id: 'color',
    },
    {
      name: 'VIN',
      selector: row => row.vin || 'N/A',
      sortable: true,
      id: 'vin',
      cell: (row) => (
        <span style={{ fontFamily: 'monospace', fontSize: '12px' }}>
          {row.vin || 'N/A'}
        </span>
      ),
    },
    {
      name: 'Precio',
      selector: row => row.precio || 0,
      sortable: true,
      id: 'precio',
      cell: (row) => formatCurrency(row.precio),
    },
  ], []);

  const customStyles = {
    headRow: {
      style: {
        backgroundColor: '#d3dbdb82',
        borderBottom: '1px solid #efefef',
        fontWeight: 600,
      },
    },
    headCells: {
      style: {
        fontSize: '13px',
        fontWeight: 600,
        padding: '0.65rem 0.5rem',
      },
    },
    cells: {
      style: {
        fontSize: '13px',
        fontWeight: 400,
        padding: '10px',
        backgroundColor: 'white',
      },
    },
    rows: {
      style: {
        backgroundColor: 'white',
        borderBottom: '1px solid #efefef',
      },
    },
  };

  if (error) {
    return (
      <Alert variant="danger" role="alert">
        <Alert.Heading>Error al cargar autos</Alert.Heading>
        <p>{error}</p>
      </Alert>
    );
  }

  return (
    <>
      <Card className="border rounded-2" style={{ background: '#f8f8f8' }}>
        <Card.Header className="py-3" style={{ background: '#f8f8f8' }}>
          <div className="d-flex justify-content-start align-items-center gap-2 flex-wrap">
            <Button
              variant="outline-success"
              size="sm"
              className="px-4"
              onClick={handleAdd}
              disabled={loading}
              aria-label="Agregar nuevo auto"
            >
              <i className="bi bi-plus-circle" aria-hidden="true"></i> Agregar
            </Button>
            <Button
              variant="outline-primary"
              size="sm"
              className="px-4"
              onClick={handleEdit}
              disabled={loading || selectedRows.length === 0}
              aria-label={`Editar auto${selectedRows.length > 1 ? 's' : ''} seleccionado${selectedRows.length > 1 ? 's' : ''}`}
            >
              <i className="bi bi-pencil" aria-hidden="true"></i> Editar
            </Button>
            <Button
              variant="outline-danger"
              size="sm"
              className="px-4"
              onClick={handleDelete}
              disabled={loading || selectedRows.length === 0}
              aria-label={`Eliminar ${selectedRows.length} auto${selectedRows.length > 1 ? 's' : ''} seleccionado${selectedRows.length > 1 ? 's' : ''}`}
            >
              <i className="bi bi-trash3" aria-hidden="true"></i> Eliminar
            </Button>
            {selectedRows.length > 0 && (
              <span className="text-muted small ms-auto" aria-live="polite">
                {selectedRows.length} auto{selectedRows.length > 1 ? 's' : ''} seleccionado{selectedRows.length > 1 ? 's' : ''}
              </span>
            )}
          </div>
        </Card.Header>
        <Card.Body>
          <DataTable
            columns={columns}
            data={autos}
            selectableRows
            selectableRowsHighlight
            onSelectedRowsChange={handleSelectionChange}
            clearSelectedRows={toggleCleared}
            pagination
            paginationServer
            paginationTotalRows={totalCount}
            paginationDefaultPage={pagination.pageNumber + 1}
            paginationPerPage={pagination.pageSize}
            paginationRowsPerPageOptions={[10, 20, 30, 50]}
            onChangePage={handlePageChange}
            onChangeRowsPerPage={handlePerRowsChange}
            onSort={handleSort}
            sortServer
            defaultSortFieldId={pagination.sortField}
            defaultSortAsc={pagination.sortType === 0}
            customStyles={customStyles}
            noDataComponent="No hay autos disponibles"
            progressPending={loading}
            progressComponent={<Spinner animation="border" variant="primary" />}
            paginationComponentOptions={{
              rowsPerPageText: 'Filas por página:',
              rangeSeparatorText: 'de',
              noRowsPerPage: false,
            }}
            fixedHeader
            fixedHeaderScrollHeight="300px"
            aria-label="Tabla de autos"
          />
        </Card.Body>
      </Card>

      {showAddModal && (
        <AddAutoModal
          show={showAddModal}
          onHide={() => setShowAddModal(false)}
          onSave={handleSaveAdd}
        />
      )}

      {showEditModal && (
        <EditAutoModal
          show={showEditModal}
          onHide={() => {
            setShowEditModal(false);
            setAutoToEdit(null);
          }}
          auto={autoToEdit}
          onSave={handleSaveEdit}
        />
      )}
    </>
  );
};

export default AutosTable;