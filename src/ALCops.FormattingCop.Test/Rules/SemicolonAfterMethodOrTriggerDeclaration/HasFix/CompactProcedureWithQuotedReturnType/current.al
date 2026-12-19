codeunit 50100 MyCodeunit
{
    local procedure GetRecord() Result: Record "My Table"[|;|]begin exit(Result); end;
}

table 50100 "My Table"
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
