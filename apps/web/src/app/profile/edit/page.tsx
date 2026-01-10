'use client';

import { useEffect, useState } from 'react';
import { useRouter } from 'next/navigation';
import { fetchFromApi } from '@/lib/api';

export default function EditProfilePage() {
    const router = useRouter();
    const [loading, setLoading] = useState(false);
    const [formData, setFormData] = useState({
        displayName: '',
        bio: '',
        languages: '',
        ageRange: '',
        contactPhone: '',
        profileImageUrl: '',
        isAvailableAsCompanion: false
    });

    useEffect(() => {
        fetchFromApi('/profiles/me').then(data => {
            setFormData({
                displayName: data.displayName || '',
                bio: data.bio || '',
                languages: data.languages ? data.languages.join(', ') : '',
                ageRange: data.ageRange || '',
                contactPhone: '',
                profileImageUrl: data.profileImageUrl || '',
                isAvailableAsCompanion: data.isAvailableAsCompanion || false
            });
        });
    }, []);

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        setLoading(true);

        try {
            await fetchFromApi('/profiles', {
                method: 'POST',
                body: JSON.stringify({
                    ...formData,
                    ageRange: formData.ageRange,
                    displayName: formData.displayName,
                    profileImageUrl: formData.profileImageUrl,
                    languages: formData.languages.split(',').map(s => s.trim()).filter(s => s)
                })
            });
            router.push('/dashboard');
        } catch (err) {
            alert('Failed to update profile');
        } finally {
            setLoading(false);
        }
    };

    return (
        <div className="min-h-screen bg-slate-50 p-6 flex flex-col items-center">
            <div className="w-full max-w-2xl bg-white rounded-xl shadow-sm border border-slate-100 p-8">
                <h1 className="text-2xl font-bold text-slate-900 mb-6">Edit Profile</h1>

                <form onSubmit={handleSubmit} className="space-y-6">
                    <div>
                        <label className="block text-sm font-medium text-slate-700 mb-1">Display Name</label>
                        <input
                            type="text"
                            className="w-full px-4 py-2 border rounded-lg"
                            placeholder="Your name"
                            value={formData.displayName}
                            onChange={e => setFormData({ ...formData, displayName: e.target.value })}
                            required
                        />
                    </div>

                    <div>
                        <label className="block text-sm font-medium text-slate-700 mb-1">Bio</label>
                        <textarea
                            rows={4}
                            className="w-full px-4 py-2 border rounded-lg"
                            placeholder="Tell us about yourself..."
                            value={formData.bio}
                            onChange={e => setFormData({ ...formData, bio: e.target.value })}
                        />
                    </div>

                    <div>
                        <label className="block text-sm font-medium text-slate-700 mb-1">Languages Spoken (comma separated)</label>
                        <input
                            type="text"
                            className="w-full px-4 py-2 border rounded-lg"
                            placeholder="English, Hindi, Spanish"
                            value={formData.languages}
                            onChange={e => setFormData({ ...formData, languages: e.target.value })}
                        />
                    </div>

                    <div>
                        <label className="block text-sm font-medium text-slate-700 mb-1">Age Range</label>
                        <input
                            type="text"
                            className="w-full px-4 py-2 border rounded-lg"
                            placeholder="18-25, 26-35, 36-50"
                            value={formData.ageRange}
                            onChange={e => setFormData({ ...formData, ageRange: e.target.value })}
                            required
                        />
                    </div>

                    <div>
                        <label className="block text-sm font-medium text-slate-700 mb-1">Contact Phone (optional)</label>
                        <input
                            type="tel"
                            className="w-full px-4 py-2 border rounded-lg"
                            placeholder="+1 555 123 4567"
                            value={formData.contactPhone}
                            onChange={e => setFormData({ ...formData, contactPhone: e.target.value })}
                        />
                    </div>

                    <div>
                        <label className="block text-sm font-medium text-slate-700 mb-1">Profile Image URL (optional)</label>
                        <input
                            type="url"
                            className="w-full px-4 py-2 border rounded-lg"
                            placeholder="https://..."
                            value={formData.profileImageUrl}
                            onChange={e => setFormData({ ...formData, profileImageUrl: e.target.value })}
                        />
                    </div>

                    <div className="flex items-center gap-3 p-4 bg-slate-50 rounded-lg border border-slate-200">
                        <input
                            type="checkbox"
                            id="isCompanion"
                            className="w-5 h-5 text-indigo-600 rounded"
                            checked={formData.isAvailableAsCompanion}
                            onChange={e => setFormData({ ...formData, isAvailableAsCompanion: e.target.checked })}
                        />
                        <label htmlFor="isCompanion" className="font-medium text-slate-900">
                            I want to be a Companion (Earn money)
                        </label>
                    </div>

                    <button
                        type="submit"
                        disabled={loading}
                        className="w-full bg-indigo-600 hover:bg-indigo-700 text-white font-bold py-3 rounded-lg transition-colors"
                    >
                        Save Profile
                    </button>
                </form>
            </div>
        </div>
    );
}
