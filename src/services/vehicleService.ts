import { apiFetch, apiJson, notifyApiResourceChanged, subscribeToApiResource } from './apiClient';
import { deletePublicImage } from './cloudinaryService';
import type { Vehicle, VehicleWritePayload } from '../types/vehicle';

export const addVehicle = async (vehicleData: VehicleWritePayload): Promise<Vehicle> => {
  const vehicle = await apiJson<Vehicle>('/api/vehicles', {
    method: 'POST',
    body: JSON.stringify(vehicleData),
  }, true);
  notifyApiResourceChanged('vehicles');
  return vehicle;
};

export const updateVehicle = async (
  id: string | number,
  vehicleData: VehicleWritePayload,
): Promise<Vehicle> => {
  const vehicle = await apiJson<Vehicle>(`/api/vehicles/${encodeURIComponent(id)}`, {
    method: 'PUT',
    body: JSON.stringify(vehicleData),
  }, true);
  notifyApiResourceChanged('vehicles');
  return vehicle;
};

export const deleteVehicle = async (id: string | number) => {
  const vehicle = await apiJson<Vehicle>(
    `/api/vehicles/${encodeURIComponent(id)}`,
    {},
    true,
  );

  for (const imageUrl of vehicle.images) {
    await deletePublicImage(imageUrl);
  }

  await apiFetch(`/api/vehicles/${encodeURIComponent(id)}`, { method: 'DELETE' }, true);
  notifyApiResourceChanged('vehicles');
};

export const getVehicles = async (): Promise<Vehicle[]> => {
  return apiJson<Vehicle[]>('/api/vehicles');
};

export const subscribeToVehicles = (
  callback: (vehicles: Vehicle[]) => void,
  onError?: (error: unknown) => void,
) => {
  return subscribeToApiResource<Vehicle[]>('vehicles', '/api/vehicles', callback, false, onError);
};