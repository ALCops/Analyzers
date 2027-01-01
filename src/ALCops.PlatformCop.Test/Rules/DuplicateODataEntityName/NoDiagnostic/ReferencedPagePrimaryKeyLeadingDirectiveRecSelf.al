// The base page is declared in DependencyProject/ReferencedPagePrimaryKeyLeadingDirectiveRecSelf.al
pageextension 50100 MyPageExt extends MyPage
{
    layout
    {
        addlast(Lines)
        {
            field([|Primary_Key|]; Rec.MyField) { }
        }
    }
}
