import { redirect } from "next/navigation";

export default function TripsCreateRedirect() {
    redirect("/app/trips/new");
}
