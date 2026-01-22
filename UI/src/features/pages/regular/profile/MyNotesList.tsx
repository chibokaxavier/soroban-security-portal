import React, { useState, useEffect } from "react";
import {
    Paper,
    Typography,
    List,
    ListItem,
    ListItemText,
    CircularProgress,
    Divider,
    Button,
    Box
} from "@mui/material";
import { useNavigate } from "react-router-dom";
import { PersonalNote } from "../../../../api/soroban-security-portal/models/personal-note";
import { getMyPersonalNotesCall, deletePersonalNoteCall } from "../../../../api/soroban-security-portal/soroban-security-portal-api";

export const MyNotesList: React.FC = () => {
    const [notes, setNotes] = useState<PersonalNote[]>([]);
    const [loading, setLoading] = useState<boolean>(true);
    const navigate = useNavigate();

    useEffect(() => {
        fetchNotes();
    }, []);

    const fetchNotes = async () => {
        try {
            setLoading(true);
            const data = await getMyPersonalNotesCall();
            setNotes(data);
        } catch (error) {
            console.error("Failed to fetch notes", error);
        } finally {
            setLoading(false);
        }
    };

    const handleDelete = async (id: number) => {
        if (window.confirm("Are you sure you want to delete this note?")) {
            try {
                await deletePersonalNoteCall(id);

                fetchNotes();
            } catch (error) {
                console.error("Failed to delete note", error);
            }
        }
    }

    if (loading) {
        return <CircularProgress />;
    }

    if (notes.length === 0) {
        return (
            <Paper sx={{ p: 3, textAlign: "center" }}>
                <Typography variant="body1" color="textSecondary">
                    You haven't written any notes yet.
                </Typography>
            </Paper>
        );
    }

    return (
        <Paper sx={{ p: 0 }}>
            <List>
                {notes.map((note, index) => (
                    <React.Fragment key={note.id}>
                        <ListItem alignItems="flex-start">
                            <ListItemText
                                primary={
                                    <Box display="flex" justifyContent="space-between" alignItems="center" flexWrap="wrap" gap={1}>
                                        <Typography variant="subtitle1" component="span" fontWeight="bold">
                                            Vulnerability #{note.vulnerabilityId}
                                        </Typography>
                                        <Typography variant="caption" color="textSecondary">
                                            {new Date(note.updatedAt).toLocaleDateString()}
                                        </Typography>
                                    </Box>
                                }
                                secondary={
                                    <React.Fragment>
                                        <Typography
                                            sx={{ mb: 1, display: '-webkit-box', WebkitLineClamp: 2, WebkitBoxOrient: 'vertical', overflow: 'hidden' }}
                                            component="span"
                                            variant="body2"
                                            color="text.primary"
                                        >
                                            {note.note}
                                        </Typography>
                                        <Box mt={1}>
                                            <Button
                                                size="small"
                                                variant="outlined"
                                                onClick={() => navigate(`/vulnerability/${note.vulnerabilityId}`)}
                                                sx={{ mr: 1 }}
                                            >
                                                View
                                            </Button>
                                            <Button
                                                size="small"
                                                color="error"
                                                onClick={() => handleDelete(note.id)}
                                            >
                                                Delete
                                            </Button>
                                        </Box>
                                    </React.Fragment>
                                }
                            />
                        </ListItem>
                        {index < notes.length - 1 && <Divider component="li" />}
                    </React.Fragment>
                ))}
            </List>
        </Paper>
    );
};
