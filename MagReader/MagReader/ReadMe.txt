COMPILED ONLY FOR 32 bit PLATFORM UNDER VISUAL STUDIO 2005!!!

When compiling MagReader C++ project, be sure to go to project>properties>configuration properties>linker>input

add to "Additional dependency" -> Nafxcwd.lib Libcmtd.lib

add to "ignore specific library" -> Nafxcwd.lib;Libcmtd.lib <---- this is most important, you can ignore the tope and bottom settings

order of libraries is important( Nafxcwd.lib;Libcmtd.lib).

You need to set "ignore specific library" to bypass the compiler errors " error LNK2005: '?' already defined in LIBCMTD.lib"

For more details see: http://stackoverflow.com/questions/1146338/error-lnk2005-new-and-delete-already-defined-in-libcmtd-libnew-obj
