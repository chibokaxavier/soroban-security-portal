import React, { useState, useEffect } from "react";
import { Button, TextField, Box, Typography, Paper, CircularProgress } from "@mui/material";
import { PersonalNote } from "../../api/soroban-security-portal/models/personal-note";
import { addOrUpdatePersonalNoteCall, getPersonalNoteCall } from "../../api/soroban-security-portal/soroban-security-portal-api";

interface PersonalNoteSectionProps {
  vulnerabilityId: number;
}

export const PersonalNoteSection: React.FC<PersonalNoteSectionProps> = ({ vulnerabilityId }) => {
  const [note, setNote] = useState<string>("");
  const [loading, setLoading] = useState<boolean>(false);
  const [saving, setSaving] = useState<boolean>(false);
  const [lastSaved, setLastSaved] = useState<Date | null>(null);

  useEffect(() => {
    const fetchNote = async () => {
      setLoading(true);
      try {
        const result = await getPersonalNoteCall(vulnerabilityId);
        if (result && result.note) {
          setNote(result.note);
          setLastSaved(new Date(result.updatedAt));
        } else {
          setNote("");
        }
      } catch (error) {
        console.error("Failed to fetch personal note", error);
      } finally {
        setLoading(false);
      }
    };

    if (vulnerabilityId) {
      fetchNote();
    }
  }, [vulnerabilityId]);

  const handleSave = async () => {
    setSaving(true);
    try {
      const personalNote: PersonalNote = {
        id: 0, // Backend ignores this for upsert logic if based on User+VulnID, or handles it
        loginId: 0, // Backend sets this contextually
        vulnerabilityId: vulnerabilityId,
        note: note,
        updatedAt: new Date().toISOString()
      };
      const result = await addOrUpdatePersonalNoteCall(personalNote);
      setNote(result.note);
      setLastSaved(new Date(result.updatedAt));
    } catch (error) {
      console.error("Failed to save note", error);
    } finally {
      setSaving(false);
    }
  };

  if (loading) {
    return <CircularProgress size={20} />;
  }

  return (
    <Paper sx={{ p: 2, mt: 2 }}>
      <Typography variant="h6" gutterBottom>Personal Notes</Typography>
      <Typography variant="body2" color="textSecondary" sx={{ mb: 2 }}>
        Only you can see this note.
      </Typography>
      <TextField
        fullWidth
        multiline
        rows={4}
        variant="outlined"
        placeholder="Add your private notes about this vulnerability here..."
        value={note}
        onChange={(e) => setNote(e.target.value)}
        sx={{ mb: 2 }}
      />
      <Box display="flex" justifyContent="space-between" alignItems="center" flexWrap="wrap" gap={1}>
        <Typography variant="caption" color="textSecondary">
          {lastSaved ? `Last saved: ${lastSaved.toLocaleString()}` : ""}
        </Typography>
        <Button
          variant="contained"
          color="primary"
          onClick={handleSave}
          disabled={saving}
        >
          {saving ? "Saving..." : "Save Note"}
        </Button>
      </Box>
    </Paper>
  );
};
