'use client';

import { useState } from 'react';
import { useRouter } from 'next/navigation';
import { fetchFromApi } from '@/lib/api';

export default function CreateTripPage() {
    const router = useRouter();
    const [loading, setLoading] = useState(false);
    const [formData, setFormData] = useState({
        originAirport: '',
        destinationAirport: '',
        travelDate: '',
        assistanceNeeded: 0, // 0=GeneralSupport
        notes: '',
        offerAmount: 50
    });

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        setLoading(true);

        try {
            await fetchFromApi('/travelrequests', {
                method: 'POST',
                body: JSON.stringify(formData)
            });
            router.push('/dashboard');
        } catch (err) {
            alert('Failed to create trip');
        } finally {
            setLoading(false);
        }
    };

    return (
        <div className="min-h-screen bg-slate-50 p-6 flex flex-col items-center">
            <div className="w-full max-w-2xl bg-white rounded-xl shadow-sm border border-slate-100 p-8">
                <h1 className="text-2xl font-bold text-slate-900 mb-6">Create New Trip Request</h1>

                <form onSubmit={handleSubmit} className="space-y-6">
                    <div className="grid grid-cols-2 gap-4">
                        <div>
                            <label className="block text-sm font-medium text-slate-700 mb-1">From (Airport)</label>
                            <input
                                type="text" required placeholder="JFK"
                                className="w-full px-4 py-2 border rounded-lg"
                                value={formData.originAirport}
                                onChange={e => setFormData({ ...formData, originAirport: e.target.value })}
                            />
                        </div>
                        <div>
                            <label className="block text-sm font-medium text-slate-700 mb-1">To (Airport)</label>
                            <input
                                type="text" required placeholder="BOM"
                                className="w-full px-4 py-2 border rounded-lg"
                                value={formData.destinationAirport}
                                onChange={e => setFormData({ ...formData, destinationAirport: e.target.value })}
                            />
                        </div>
                    </div>

                    <div>
                        <label className="block text-sm font-medium text-slate-700 mb-1">Date of Travel</label>
                        <input
                            type="date" required
                            className="w-full px-4 py-2 border rounded-lg"
                            value={formData.travelDate}
                            onChange={e => setFormData({ ...formData, travelDate: e.target.value })}
                        />
                    </div>

                    <div>
                        <label className="block text-sm font-medium text-slate-700 mb-1">Assistance Needed</label>
                        <select
                            className="w-full px-4 py-2 border rounded-lg"
                            value={formData.assistanceNeeded}
                            onChange={e => setFormData({ ...formData, assistanceNeeded: Number(e.target.value) })}
                        >
                            <option value={0}>General Support</option>
                            <option value={1}>Luggage Help</option>
                            <option value={2}>Navigation Help</option>
                            <option value={3}>Language Help</option>
                            <option value={4}>Medical Assistance</option>
                            <option value={7}>Emergency Escort</option>
                        </select>
                    </div>

                    <div>
                        <label className="block text-sm font-medium text-slate-700 mb-1">Your Offer ($)</label>
                        <input
                            type="number" min="0" required
                            className="w-full px-4 py-2 border rounded-lg"
                            value={formData.offerAmount}
                            onChange={e => setFormData({ ...formData, offerAmount: Number(e.target.value) })}
                        />
                    </div>

                    <div>
                        <label className="block text-sm font-medium text-slate-700 mb-1">Notes for Companion</label>
                        <textarea
                            rows={3}
                            className="w-full px-4 py-2 border rounded-lg"
                            placeholder="I am a first time flyer..."
                            value={formData.notes}
                            onChange={e => setFormData({ ...formData, notes: e.target.value })}
                        />
                    </div>

                    <button
                        type="submit"
                        disabled={loading}
                        className="w-full bg-indigo-600 hover:bg-indigo-700 text-white font-bold py-3 rounded-lg transition-colors"
                    >
                        {loading ? 'Posting...' : 'Post Request'}
                    </button>
                </form>
            </div>
        </div>
    );
}
