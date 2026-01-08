'use client';

import { useEffect, useState } from 'react';
import Link from 'next/link';
import { useRouter } from 'next/navigation';
import { fetchFromApi } from '@/lib/api';

interface UserProfile {
    fullName: string;
    trustScore: number;
    isVerified: string;
}

interface TravelRequest {
    id: string;
    originAirport: string;
    destinationAirport: string;
    travelDate: string;
    status: number; // Enum: 0=Open
}

export default function DashboardPage() {
    const [profile, setProfile] = useState<UserProfile | null>(null);
    const [trips, setTrips] = useState<TravelRequest[]>([]);
    const [loading, setLoading] = useState(true);
    const router = useRouter();

    useEffect(() => {
        const loadDashboard = async () => {
            try {
                const profileData = await fetchFromApi('/profiles/me');
                setProfile(profileData);

                const tripsData = await fetchFromApi('/travelrequests');
                setTrips(tripsData);
            } catch (err) {
                console.error('Failed to load dashboard', err);
                router.push('/login');
            } finally {
                setLoading(false);
            }
        };

        loadDashboard();
    }, [router]);

    if (loading) return <div className="p-8 text-center">Loading...</div>;

    return (
        <div className="min-h-screen bg-slate-50 p-6">
            <div className="max-w-4xl mx-auto space-y-6">
                {/* Header / Trust Score */}
                <div className="bg-white p-6 rounded-xl shadow-sm border border-slate-100 flex justify-between items-center">
                    <div>
                        <h1 className="text-2xl font-bold text-slate-800">Hello, {profile?.fullName}</h1>
                        <div className="flex items-center gap-2 mt-1">
                            {profile?.isVerified ? (
                                <span className="bg-green-100 text-green-700 text-xs px-2 py-0.5 rounded-full font-medium">Verified ID</span>
                            ) : (
                                <Link href="/verification" className="bg-yellow-100 text-yellow-700 text-xs px-2 py-0.5 rounded-full font-medium hover:bg-yellow-200">Pending Verification</Link>
                            )}
                        </div>
                    </div>
                    <div className="text-right">
                        <div className="text-sm text-slate-500 font-medium">TRUST SCORE</div>
                        <div className={`text-3xl font-bold ${profile && profile.trustScore >= 80 ? 'text-green-600' : 'text-indigo-600'}`}>
                            {profile?.trustScore}
                        </div>
                    </div>
                </div>

                {/* Action Bar */}
                <div className="grid grid-cols-2 lg:grid-cols-4 gap-4">
                    <Link href="/trips/create" className="bg-indigo-600 hover:bg-indigo-700 text-white p-4 rounded-xl flex flex-col items-center justify-center gap-2 transition-colors">
                        <svg className="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 4v16m8-8H4" /></svg>
                        <span className="font-medium">New Trip</span>
                    </Link>
                    <Link href="/profile/edit" className="bg-white border border-slate-200 hover:border-slate-300 text-slate-700 p-4 rounded-xl flex flex-col items-center justify-center gap-2 transition-all">
                        <svg className="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z" /></svg>
                        <span className="font-medium">Edit Profile</span>
                    </Link>
                </div>

                {/* Trips List */}
                <div>
                    <h2 className="text-xl font-bold text-slate-800 mb-4">Your Trips</h2>
                    {trips.length === 0 ? (
                        <div className="bg-white p-8 rounded-xl border border-slate-100 text-center text-slate-500">
                            No active trips found. Start by requesting a companion.
                        </div>
                    ) : (
                        <div className="space-y-4">
                            {trips.map((trip) => (
                                <div key={trip.id} className="bg-white p-5 rounded-xl border border-slate-100 flex justify-between items-center hover:shadow-md transition-shadow">
                                    <div>
                                        <div className="flex items-center gap-3 text-lg font-bold text-slate-800">
                                            <span>{trip.originAirport}</span>
                                            <svg className="w-4 h-4 text-slate-400" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M17 8l4 4m0 0l-4 4m4-4H3" /></svg>
                                            <span>{trip.destinationAirport}</span>
                                        </div>
                                        <div className="text-sm text-slate-500 mt-1">
                                            {new Date(trip.travelDate).toLocaleDateString()}
                                        </div>
                                    </div>
                                    <div className="text-right">
                                        <span className="bg-blue-50 text-blue-600 px-3 py-1 rounded-full text-xs font-bold uppercase tracking-wider">
                                            {trip.status === 0 ? 'OPEN' : 'PENDING'}
                                        </span>
                                    </div>
                                </div>
                            ))}
                        </div>
                    )}
                </div>
            </div>
        </div>
    );
}
