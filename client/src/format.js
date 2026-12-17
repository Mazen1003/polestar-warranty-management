export const draftStatus = "Utkast";
export const submittedStatus = "Inskickat";
export const isAdvisor = (user) => user.role === "Servicerådgivare";
export const isHandler = (user) => user.role === "Handläggare";
export const formatId = (id) => `Ä-${String(id).padStart(3, "0")}`;
export const formatCost = (cost) => (cost == null ? "–" : `${cost.toLocaleString("sv-SE", { minimumFractionDigits: Number.isInteger(cost) ? 0 : 2 })} kr`);
export const formatMileage = (mileage) => (mileage == null ? "–" : `${mileage.toLocaleString("sv-SE")} km`);
export const formatDateTime = (value) => new Date(value).toLocaleString("sv-SE", { dateStyle: "short", timeStyle: "short" });
