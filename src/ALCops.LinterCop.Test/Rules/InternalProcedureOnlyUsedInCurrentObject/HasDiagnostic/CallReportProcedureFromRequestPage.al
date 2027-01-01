report 50100 MyReport
{
    ProcessingOnly = true;

    requestpage
    {
        trigger OnOpenPage()
        begin
            MyProcedure();
        end;
    }

    internal procedure [|MyProcedure|]()
    begin
    end;
}
