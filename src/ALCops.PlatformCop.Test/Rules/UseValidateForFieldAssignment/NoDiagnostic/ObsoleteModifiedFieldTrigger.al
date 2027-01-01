table 50100 "Sales Line"
{
    fields
    {
        field(1; "Document No."; Code[20]) { }
        field(2; "Unit Price"; Decimal)
        {
            ObsoleteState = Pending;
            ObsoleteReason = 'Replaced';
        }
    }
}

tableextension 50101 "Sales Line Ext" extends "Sales Line"
{
    fields
    {
        modify("Unit Price")
        {
            trigger OnAfterValidate()
            begin
                Rec.[|"Document No."|] := 'DOC001';
            end;
        }
    }
}
