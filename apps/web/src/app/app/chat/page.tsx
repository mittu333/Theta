"use client";

import { useState, useEffect } from "react";
import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { fetchFromApi } from "@/lib/api";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Card } from "@/components/ui/card";
import { cn } from "@/lib/utils";
import { Send } from "lucide-react";
import { useSearchParams } from "next/navigation";
import { useAuth } from "@/contexts/AuthContext";
import { validateChatMessage } from "@/lib/chatModeration";

export default function ChatPage() {
    const [selectedChatId, setSelectedChatId] = useState<number | null>(null);
    const searchParams = useSearchParams();

    const { data: chats, isLoading, isError } = useQuery<any[]>({
        queryKey: ['chats'],
        queryFn: () => fetchFromApi('/v1/chats')
    });

    useEffect(() => {
        const matchId = searchParams.get("matchId");
        if (!matchId || !chats?.length) return;
        const chat = chats.find(c => String(c.matchId) === matchId);
        if (chat) setSelectedChatId(chat.id);
    }, [searchParams, chats]);

    return (
        <div className="flex h-[calc(100vh-20rem)] rounded-xl border bg-card text-card-foreground shadow overflow-hidden">
            <div className="w-80 border-r flex flex-col">
                <div className="p-4 border-b font-semibold bg-muted/20">Messages</div>
                <div className="flex-1 overflow-y-auto">
                    {isLoading && (
                        <div className="p-4 text-sm text-muted-foreground">Loading conversations...</div>
                    )}
                    {isError && (
                        <div className="p-4 text-sm text-red-600">Unable to load messages.</div>
                    )}
                    {!isLoading && chats?.length === 0 && (
                        <div className="p-4 text-sm text-muted-foreground">No messages yet.</div>
                    )}
                    {chats?.map(chat => (
                        <div
                            key={chat.id}
                            onClick={() => setSelectedChatId(chat.id)}
                            className={cn(
                                "p-4 border-b cursor-pointer hover:bg-muted/50 transition-colors",
                                selectedChatId === chat.id && "bg-muted"
                            )}
                            data-testid="chat-thread"
                        >
                            <div className="font-medium">{chat.otherUserName}</div>
                            <div className="text-sm text-muted-foreground truncate">{chat.lastMessage}</div>
                        </div>
                    ))}
                </div>
            </div>
            <div className="flex-1 flex flex-col bg-slate-50/50">
                {selectedChatId ? (
                    <ChatWindow chatId={selectedChatId} />
                ) : (
                    <div className="flex-1 flex items-center justify-center text-muted-foreground">
                        Select a conversation to start messaging
                    </div>
                )}
            </div>
        </div>
    );
}

function ChatWindow({ chatId }: { chatId: number }) {
    const queryClient = useQueryClient();
    const [text, setText] = useState("");
    const [toast, setToast] = useState<string | null>(null);
    const { user } = useAuth();

    const { data: messages } = useQuery<any[]>({
        queryKey: ['messages', chatId],
        queryFn: () => fetchFromApi(`/v1/chats/${chatId}/messages`),
        refetchInterval: 5000 // Poll every 5s
    });

    const sendMutation = useMutation({
        mutationFn: (body: string) => fetchFromApi(`/v1/chats/${chatId}/messages`, {
            method: 'POST',
            body: JSON.stringify({ body })
        }),
        onSuccess: () => {
            setText("");
            queryClient.invalidateQueries({ queryKey: ['messages', chatId] });
        },
        onError: (error: any) => {
            setToast(error?.message || "Message blocked");
        }
    });

    const handleSend = (e: React.FormEvent) => {
        e.preventDefault();
        if (!text.trim()) return;
        const moderation = validateChatMessage(text);
        if (!moderation.ok) {
            setToast(moderation.reason);
            return;
        }
        sendMutation.mutate(text);
    }

    return (
        <>
            {toast && (
                <div className="px-4 py-2 text-xs bg-amber-50 text-amber-900 border-b border-amber-200/60">
                    {toast}
                </div>
            )}
            <div className="flex-1 overflow-y-auto p-4 space-y-4">
                {messages?.map(msg => (
                    <div key={msg.id} className={cn("flex", msg.senderId === user?.id ? "justify-end" : "justify-start")}>
                        <div className={cn(
                            "max-w-[70%] rounded-lg px-4 py-2 text-sm",
                            msg.senderId === user?.id ? "bg-primary text-primary-foreground" : "bg-white border"
                        )}>
                            {msg.body}
                        </div>
                    </div>
                ))}
            </div>
            <div className="p-4 border-t bg-background">
                <form onSubmit={handleSend} className="flex gap-2">
                    <Input
                        value={text}
                        onChange={e => setText(e.target.value)}
                        placeholder="Type a message..."
                        className="flex-1"
                    />
                    <Button type="submit" size="icon" aria-label="Send message" disabled={sendMutation.isPending}>
                        <Send className="h-4 w-4" />
                    </Button>
                </form>
            </div>
        </>
    )
}
