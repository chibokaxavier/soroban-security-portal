import { Vulnerability } from "./vulnerability";

export interface PersonalNote {
    id: number;
    loginId: number;
    vulnerabilityId: number;
    vulnerability?: Vulnerability;
    note: string;
    updatedAt: string;
}
