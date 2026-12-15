export const draftStatus = "Utkast";
export const isAdvisor = (user) => user.role === "Servicerådgivare";
export const formatId = (id) => `Ä-${String(id).padStart(3, "0")}`;
export const formatCost = (cost) => (cost == null ? "–" : `${cost.toLocaleString("sv-SE", { minimumFractionDigits: Number.isInteger(cost) ? 0 : 2 })} kr`);
export const formatMileage = (mileage) => (mileage == null ? "–" : `${mileage.toLocaleString("sv-SE")} km`);
