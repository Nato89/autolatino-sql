
export interface Vehicle {
     id: string;
     brand: string;
     model: string;
     year: number;
     price: number;
     km: number;
     images: string[];
     transmission: string;
     features?: string;
}

export type VehicleWritePayload = Omit<Vehicle, 'id'>;

